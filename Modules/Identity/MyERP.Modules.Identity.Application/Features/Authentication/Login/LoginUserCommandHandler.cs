using Microsoft.Extensions.Options;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Abstractions.Normalization;
using MyERP.BuildingBlocks.Application.Abstractions.Tenancy;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Authentication;
using MyERP.Modules.Identity.Application.Abstractions.Normalization;
using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Abstractions.Tokens;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Options;
using MyERP.Modules.Identity.Application.Features.Authentication.Shared;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Application.Models.Authentication;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
{
    internal sealed class LoginUserCommandHandler : ICommandHandler<LoginUserCommand, LoginUserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserTokenRepository _tokenRepository;
        private readonly IAuditLogRepository _auditRepository;
        private readonly IUserPermissionReader _permissionReader;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ITenantProvider _tenantProvider;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IdentitySecurityOptions _securityOptions;
        private readonly IEmailNormalizer _emailNormalizer;
        private readonly IUserNameNormalizer _userNameNormalizer;

        #region ctor
        public LoginUserCommandHandler(
            IUserRepository userRepository,
            IUserTokenRepository tokenRepository,
            IAuditLogRepository auditRepository,
            IUserPermissionReader permissionReader,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ITenantProvider tenantProvider,
            IUnitOfWork unitOfWork,
            IOptions<IdentitySecurityOptions> securityOptions)
        {
            _userRepository = userRepository;
            _tokenRepository = tokenRepository;
            _auditRepository = auditRepository;
            _permissionReader = permissionReader;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _tenantProvider = tenantProvider;
            _unitOfWork = unitOfWork;
            _securityOptions = securityOptions.Value;
        }
        #endregion

        public async Task<Result<LoginUserResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            if (!_tenantProvider.HasTenant)
            {
                return Result.Failure<LoginUserResponse>(IdentityErrors.Tenant.NotResolved());
            }

            var tenantId = TenantId.Create(_tenantProvider.TenantId);
           // var tenantId = _tenantProvider.GetCurrentTenantId();

            var identifierType = LoginIdentifierDetector.Detect(request.Identifier);

            var user = await FindUserAsync(tenantId, identifierType, request.Identifier, cancellationToken);

            if (user is null)
            {
                _passwordHasher.VerifyPassword(_securityOptions.FakePasswordHash, request.Password);

                await LogFailure(request, null, "User not found", cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
            }

            var statusError = ValidateUserStatus(user, nowUtc);

            if (statusError is not null)
            {
                return Result.Failure<LoginUserResponse>(statusError);
            }

            var passwordMethod = user.LoginMethods.FirstOrDefault(x => x.Type == AuthenticationMethodType.Password);

            if (passwordMethod is null || string.IsNullOrWhiteSpace(passwordMethod.PasswordHash))
            {
                await LogFailure(request, user, "Password login method not found", cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
            }

            var verifyResult = _passwordHasher.VerifyPassword(passwordMethod.PasswordHash, request.Password);

            if (verifyResult == PasswordVerificationResult.Failed)
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                try
                {
                    var maxFailedAttempts = _securityOptions.MaxFailedAccessAttempts;
                    var lockoutDuration = TimeSpan.FromMinutes(_securityOptions.LockoutMinutes);

                    if (_securityOptions.EnableLockout)
                    {
                        user.LoginFailed(maxFailedAttempts, lockoutDuration);
                    }
                    else
                    {
                        user.LoginFailed(int.MaxValue, TimeSpan.Zero);
                    }

                    await _userRepository.UpdateAsync(user, cancellationToken);
                    await LogFailure(request, user, "Invalid password", cancellationToken);

                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    throw;
                }

                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                user.LoginSucceeded();

                if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    var newHash = _passwordHasher.HashPassword(request.Password);
                    user.ChangePassword(passwordMethod, newHash);
                }

                var sessionId = Guid.NewGuid().ToString("N");

                var roleIds = user.Roles
                    .Select(x => x.RoleId)
                    .Distinct()
                    .ToArray();

                var roles = await _permissionReader.GetRoleNamesAsync(roleIds, cancellationToken);
                var permissions = await _permissionReader.GetPermissionsAsync(roleIds, cancellationToken);

                var tokenPair = _tokenService.GenerateTokenPair(
                    new TokenGenerationContext(
                        user.Id,
                        user.TenantId,
                        user.Email.Value,
                        user.UserName?.Value ?? user.Email.Value,
                        sessionId,
                        request.DeviceId,
                        user.SecurityStamp,
                        roles,
                        permissions));

                var refreshTokenHash = _tokenService.HashRefreshToken(tokenPair.RefreshToken.Token);

                var userToken = UserToken.Create(
                    user.Id,
                    UserTokenType.RefreshToken,
                    refreshTokenHash,
                    nowUtc,
                    tokenPair.RefreshToken.ExpiresAtUtc,
                    request.DeviceId,
                    null,
                    request.IpAddress,
                    request.UserAgent,
                    sessionId);

                await _tokenRepository.AddAsync(userToken, cancellationToken);
                await _userRepository.UpdateAsync(user, cancellationToken);
                await LogSuccess(request, user, sessionId, cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return Result.Success(
                    new LoginUserResponse(
                        user.Id.Value,
                        tokenPair.AccessToken.Token,
                        tokenPair.RefreshToken.Token,
                        tokenPair.AccessToken.ExpiresAtUtc,
                        tokenPair.RefreshToken.ExpiresAtUtc,
                        sessionId,
                        user.MfaEnabled));
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private async Task<User?> FindUserAsync(TenantId tenantId, LoginIdentifierType identifierType, string identifier, CancellationToken cancellationToken)
        {
            return identifierType switch
            {
                LoginIdentifierType.Email =>
                     await _userRepository.GetByUserNameAsync(tenantId, _emailNormalizer.NormalizeEmail(identifier), cancellationToken),

                LoginIdentifierType.MobileNumber =>
                    await _userRepository.GetByMobileNumberAsync(tenantId, MobileNumber.Create(identifier).Value, cancellationToken),

                LoginIdentifierType.UserName 
                => await _userRepository.GetByUserNameAsync(tenantId, _userNameNormalizer.Normalize(identifier), cancellationToken),

                _ => null
            };
        }

        private static AppError ValidateUserStatus(User user, DateTime nowUtc)
        {
            if (user.Status == UserStatus.Suspended)
                return IdentityErrors.Authentication.UserSuspended(user.Id.Value);

            if (user.Status == UserStatus.Inactive)
                return IdentityErrors.Authentication.UserInactive(user.Id.Value);

            if (user.Status == UserStatus.Locked && user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > nowUtc)
                return IdentityErrors.Authentication.AccountLocked(user.Id.Value, user.LockoutEndUtc);

            return  AppError.None;
        }

        private async Task LogSuccess(LoginUserCommand request, User user, string sessionId, CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Success(
                user.TenantId,
                user.Id,
                "LoginSucceeded",
                "Authentication",
                "User logged in successfully.",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId,
                sessionId);

            await _auditRepository.AddAsync(entry, cancellationToken);
        }

        private async Task LogFailure(LoginUserCommand request, User? user, string description, CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Failure(
                user?.TenantId,
                user?.Id,
                "LoginFailed",
                "Authentication",
                description,
                IdentityErrors.Authentication.InvalidCredentials().Code,
                "Warning",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId);

            await _auditRepository.AddAsync(entry, cancellationToken);
        }
    }
}


//namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
//{
//    internal sealed class LoginUserCommandHandler : ICommandHandler<LoginUserCommand, LoginUserResponse>
//    {
//        private readonly IUserRepository _userRepository;
//        private readonly IUserTokenRepository _tokenRepository;
//        private readonly IAuditLogRepository _auditRepository;
//        private readonly IUserPermissionReader _permissionReader;
//        private readonly IPasswordHasher _passwordHasher;
//        private readonly ITokenService _tokenService;
//        private readonly ITenantProvider _tenantProvider;
//        private readonly IUnitOfWork _unitOfWork;
//        private readonly IdentitySecurityOptions _securityOptions;

//        #region Ctor

//        public LoginUserCommandHandler(
//    IUserRepository userRepository,
//    IUserTokenRepository tokenRepository,
//    IAuditLogRepository auditRepository,
//    IUserPermissionReader permissionReader,
//    IPasswordHasher passwordHasher,
//    ITokenService tokenService,
//    ITenantProvider tenantProvider,
//    IUnitOfWork unitOfWork,
//    IOptions<IdentitySecurityOptions> securityOptions)
//        {
//            _userRepository = userRepository;
//            _tokenRepository = tokenRepository;
//            _auditRepository = auditRepository;
//            _permissionReader = permissionReader;
//            _passwordHasher = passwordHasher;
//            _tokenService = tokenService;
//            _tenantProvider = tenantProvider;
//            _unitOfWork = unitOfWork;
//            _securityOptions = securityOptions.Value;
//        }

//        #endregion

//        public async Task<Result<LoginUserResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
//        {
//            if (!_tenantProvider.HasTenant)
//            {
//                return Result.Failure<LoginUserResponse>(IdentityErrors.Tenant.NotResolved());
//            }

//            //  var tenantId = TenantId.Create(_tenantProvider.TenantId);
//            var tenantId = TenantId.Create(_tenantProvider.TenantId);

//            var identifierType = LoginIdentifierDetector.Detect(request.Identifier);

//            var user = await FindUserAsync(tenantId, identifierType, request.Identifier, cancellationToken);

//            if (user is null)
//            {
//                _passwordHasher.VerifyPassword(_securityOptions.FakePasswordHash, request.Password);

//                await LogFailure(request, null, "User not found", cancellationToken);
//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
//            }

//            var statusError = ValidateUserStatus(user);

//            if (statusError is not null)
//            {
//                return Result.Failure<LoginUserResponse>(statusError);
//            }

//            var passwordMethod = user.LoginMethods.FirstOrDefault(x => x.Type == AuthenticationMethodType.Password);

//            if (passwordMethod is null || string.IsNullOrWhiteSpace(passwordMethod.PasswordHash))
//            {
//                await LogFailure(request, user, "Password login method not found", cancellationToken);
//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
//            }

//            var verifyResult = _passwordHasher.VerifyPassword(passwordMethod.PasswordHash, request.Password);

//            if (verifyResult == PasswordVerificationResult.Failed)
//            {
//                await _unitOfWork.BeginTransactionAsync(cancellationToken);

//                try
//                {
//                    var maxFailedAttempts = _securityOptions.MaxFailedAccessAttempts;
//                    var lockoutDuration = TimeSpan.FromMinutes(_securityOptions.LockoutMinutes);

//                    if (_securityOptions.EnableLockout)
//                    {
//                        user.LoginFailed(maxFailedAttempts, lockoutDuration);
//                    }
//                    else
//                    {
//                        user.LoginFailed(int.MaxValue, TimeSpan.Zero);
//                    }

//                    await _userRepository.UpdateAsync(user, cancellationToken);
//                    await LogFailure(request, user, "Invalid password", cancellationToken);

//                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
//                }
//                catch
//                {
//                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                    throw;
//                }

//                return Result.Failure<LoginUserResponse>(IdentityErrors.Authentication.InvalidCredentials());
//            }

//            await _unitOfWork.BeginTransactionAsync(cancellationToken);

//            try
//            {
//                user.LoginSucceeded();

//                if (verifyResult == PasswordVerificationResult.SuccessRehashNeeded)
//                {
//                    var newHash = _passwordHasher.HashPassword(request.Password);
//                    user.ChangePassword(passwordMethod, newHash);
//                }

//                var sessionId = Guid.NewGuid().ToString("N");

//                var roleIds = user.Roles
//                    .Select(x => x.RoleId)
//                    .Distinct()
//                    .ToArray();

//                var roles = await _permissionReader.GetRoleNamesAsync(roleIds, cancellationToken);

//                var permissions = await _permissionReader.GetPermissionsAsync(roleIds, cancellationToken);

//                var tokenPair = _tokenService.GenerateTokenPair(new TokenGenerationContext(
//                        user.Id,
//                        user.TenantId,
//                        user.Email.Value,
//                        user.UserName.Value,
//                        sessionId,
//                        request.DeviceId,
//                        user.SecurityStamp,
//                        roles,
//                        permissions
//                        ));

//                var refreshTokenHash = _tokenService.HashRefreshToken(tokenPair.RefreshToken.Token);

//                var userToken = UserToken.Create(user.Id, IdentityTokenTypes.RefreshToken, refreshTokenHash, tokenPair.RefreshToken.ExpiresAtUtc,
//                    request.DeviceId, null, request.IpAddress, request.UserAgent, sessionId);

//                await _tokenRepository.AddAsync(userToken, cancellationToken);
//                await _userRepository.UpdateAsync(user, cancellationToken);
//                await LogSuccess(request, user, sessionId, cancellationToken);

//                await _unitOfWork.CommitTransactionAsync(cancellationToken);

//                return Result.Success(
//                    new LoginUserResponse(
//                        user.Id.Value,
//                        tokenPair.AccessToken.Token,
//                        tokenPair.RefreshToken.Token,
//                        tokenPair.AccessToken.ExpiresAtUtc,
//                        tokenPair.RefreshToken.ExpiresAtUtc,
//                        sessionId,
//                        user.MfaEnabled));
//            }
//            catch
//            {
//                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private async Task<User?> FindUserAsync(TenantId tenantId, LoginIdentifierType identifierType, string identifier, CancellationToken cancellationToken)
//        {
//            return identifierType switch
//            {
//                LoginIdentifierType.Email =>
//                    await _userRepository.GetByEmailAsync(tenantId, Email.Create(identifier).Value, cancellationToken),

//                LoginIdentifierType.PhoneNumber =>
//                    await _userRepository.GetByPhoneNumberAsync(tenantId, PhoneNumber.Create(identifier).Value, cancellationToken),

//                LoginIdentifierType.UserName =>
//                    await _userRepository.GetByUserNameAsync(tenantId, identifier, cancellationToken),

//                _ => null
//            };
//        }

//        private static AppError? ValidateUserStatus(User user)
//        {
//            if (user.Status == UserStatus.Suspended)
//            {
//                return IdentityErrors.Authentication.UserSuspended(user.Id.Value);
//            }

//            if (user.Status == UserStatus.Inactive)
//            {
//                return IdentityErrors.Authentication.UserInactive(user.Id.Value);
//            }

//            if (user.Status == UserStatus.Locked &&
//                user.LockoutEndUtc.HasValue &&
//                user.LockoutEndUtc.Value > DateTime.UtcNow)
//            {
//                return IdentityErrors.Authentication.AccountLocked(
//                    user.Id.Value,
//                    user.LockoutEndUtc);
//            }

//            return null;
//        }

//        private async Task LogSuccess(LoginUserCommand request, User user, string sessionId, CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Success(
//                user.TenantId,
//                user.Id,
//                "LoginSucceeded",
//                "Authentication",
//                "User logged in successfully.",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId,
//                sessionId);

//            await _auditRepository.AddAsync(entry, cancellationToken);
//        }

//        private async Task LogFailure(LoginUserCommand request, User? user, string description, CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Failure(
//                user?.TenantId,
//                user?.Id,
//                "LoginFailed",
//                "Authentication",
//                description,
//                IdentityErrors.Authentication.InvalidCredentials().Code,
//                "Warning",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId);

//            await _auditRepository.AddAsync(entry, cancellationToken);
//        }
//    }

//}

/// <summary>
/// Handler مربوط به Use Case ورود کاربر به سیستم.
///
/// این Handler مسئول اجرای کامل فرآیند Login است:
///
/// 1️⃣ تشخیص نوع شناسه ورود (Email / Phone / Username)
/// 2️⃣ پیدا کردن کاربر در دیتابیس
/// 3️⃣ بررسی وضعیت حساب
/// 4️⃣ بررسی قفل بودن حساب
/// 5️⃣ بررسی صحت رمز عبور
/// 6️⃣ ثبت تلاش ناموفق در صورت خطا
/// 7️⃣ تولید AccessToken و RefreshToken
/// 8️⃣ ذخیره RefreshToken به‌صورت Hash شده
/// 9️⃣ ثبت Audit Log
/// </summary>
/// 

