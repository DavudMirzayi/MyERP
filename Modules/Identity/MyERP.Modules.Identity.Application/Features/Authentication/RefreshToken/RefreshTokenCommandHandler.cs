using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Authentication;
using MyERP.Modules.Identity.Application.Abstractions.Tokens;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken
{
    public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenCommandResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserTokenRepository _userTokenRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly IUserPermissionReader _permissionReader;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;

        public RefreshTokenCommandHandler(
            IUserRepository userRepository,
            IUserTokenRepository userTokenRepository,
            IAuditLogRepository auditLogRepository,
            IUserPermissionReader permissionReader,
            ITokenService tokenService,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _userTokenRepository = userTokenRepository;
            _auditLogRepository = auditLogRepository;
            _permissionReader = permissionReader;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<RefreshTokenCommandResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
            }

            var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

            var existingToken = await _userTokenRepository.GetByTokenHashAsync(
                refreshTokenHash,
                IdentityTokenTypes.RefreshToken,
                cancellationToken);

            if (existingToken is null)
            {
                await LogFailureAsync(
                    tenantId: null,
                    userId: null,
                    sessionId: null,
                    request: request,
                    eventType: "RefreshTokenInvalid",
                    description: "Refresh token was not found.",
                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
            }

            if (existingToken.IsExpired(DateTime.UtcNow))
            {
                await HandleReuseDetectedAsync(existingToken, request, nowUtc, cancellationToken);

                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.Token.ReuseDetected());
            }

            if (existingToken.IsExpired(nowUtc))
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                try
                {
                    existingToken.Revoke(IdentityRevocationReasons.SecurityEvent, nowUtc);

                    await _userTokenRepository.UpdateAsync(existingToken, cancellationToken);

                    await LogFailureAsync(
                        tenantId: null,
                        userId: existingToken.UserId,
                        sessionId: existingToken.SessionId,
                        request: request,
                        eventType: "RefreshTokenExpired",
                        description: "Refresh token is expired.",
                        errorCode: IdentityErrors.Token.Expired(
                            IdentityTokenTypes.RefreshToken,
                            existingToken.ExpiresAtUtc).Code,
                        cancellationToken: cancellationToken);

                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                    throw;
                }

                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.Token.Expired(
                        IdentityTokenTypes.RefreshToken,
                        existingToken.ExpiresAtUtc));
            }

            if (!IsSameDevice(existingToken, request))
            {
                await HandleSuspiciousDeviceAsync(existingToken, request, cancellationToken);

                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
            }

            var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);

            if (user is null)
            {
                await LogFailureAsync(
                    tenantId: null,
                    userId: existingToken.UserId,
                    sessionId: existingToken.SessionId,
                    request: request,
                    eventType: "RefreshTokenUserNotFound",
                    description: "Refresh token belongs to a user that no longer exists.",
                    errorCode: IdentityErrors.User.NotFound(existingToken.UserId.Value).Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure<RefreshTokenCommandResponse>(
                    IdentityErrors.User.NotFound(existingToken.UserId.Value));
            }

            var statusError = ValidateUserStatus(user, nowUtc);
            if (statusError is not null)
            {
                await LogFailureAsync(
                    tenantId: user.TenantId,
                    userId: user.Id,
                    sessionId: existingToken.SessionId,
                    request: request,
                    eventType: "RefreshTokenUserStatusInvalid",
                    description: "Refresh token denied because user status is not allowed.",
                    errorCode: statusError.Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Failure<RefreshTokenCommandResponse>(statusError);
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var roleIds = user.Roles
                    .Select(x => x.RoleId)
                    .Distinct()
                    .ToArray();

                var roles = await _permissionReader.GetRoleNamesAsync(roleIds, cancellationToken);
                var permissions = await _permissionReader.GetPermissionsAsync(roleIds, cancellationToken);

                var sessionId = existingToken.SessionId;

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

                var newRefreshTokenHash = _tokenService.HashRefreshToken(tokenPair.RefreshToken.Token);

                var newRefreshToken = UserToken.Create(
                    user.Id,
                    UserTokenType.RefreshToken,
                    newRefreshTokenHash,
                    nowUtc,
                    tokenPair.RefreshToken.ExpiresAtUtc,
                    request.DeviceId ?? existingToken.DeviceId,
                    existingToken.DeviceName,
                    request.IpAddress,
                    request.UserAgent,
                    sessionId);

                existingToken.ReplaceBy(newRefreshToken.Id, newRefreshTokenHash, nowUtc);

                await _userTokenRepository.UpdateAsync(existingToken, cancellationToken);
                await _userTokenRepository.AddAsync(newRefreshToken, cancellationToken);

                await LogSuccessAsync(user, sessionId, request, cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return Result.Success(
                    new RefreshTokenCommandResponse(
                        tokenPair.AccessToken.Token,
                        tokenPair.RefreshToken.Token,
                        tokenPair.AccessToken.ExpiresAtUtc,
                        tokenPair.RefreshToken.ExpiresAtUtc));
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private async Task HandleReuseDetectedAsync(
            UserToken existingToken,
            RefreshTokenCommand request,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                if (!string.IsNullOrWhiteSpace(existingToken.SessionId))
                {
                    await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
                        existingToken.UserId,
                        existingToken.SessionId,
                        IdentityRevocationReasons.RefreshTokenReuseDetected,
                        cancellationToken);
                }
                else
                {
                    await _userTokenRepository.RevokeAllActiveRefreshTokensAsync(
                        existingToken.UserId,
                        IdentityRevocationReasons.RefreshTokenReuseDetected,
                        cancellationToken);
                }

                await LogFailureAsync(
                    tenantId: null,
                    userId: existingToken.UserId,
                    sessionId: existingToken.SessionId,
                    request: request,
                    eventType: "RefreshTokenReuseDetected",
                    description: "Revoked refresh token was used again.",
                    errorCode: IdentityErrors.Token.ReuseDetected().Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private async Task HandleSuspiciousDeviceAsync(
            UserToken existingToken,
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                if (!string.IsNullOrWhiteSpace(existingToken.SessionId))
                {
                    await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
                        existingToken.UserId,
                        existingToken.SessionId,
                        IdentityRevocationReasons.SecurityEvent,
                        cancellationToken);
                }

                await LogFailureAsync(
                    tenantId: null,
                    userId: existingToken.UserId,
                    sessionId: existingToken.SessionId,
                    request: request,
                    eventType: "RefreshTokenDeviceMismatch",
                    description: "Refresh token was used from a different device.",
                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private static bool IsSameDevice(UserToken token, RefreshTokenCommand request)
        {
            if (string.IsNullOrWhiteSpace(token.DeviceId))
                return true;

            if (string.IsNullOrWhiteSpace(request.DeviceId))
                return true;

            return string.Equals(token.DeviceId, request.DeviceId, StringComparison.OrdinalIgnoreCase);
        }

        private static AppError? ValidateUserStatus(User user, DateTime nowUtc)
        {
            if (user.Status == UserStatus.Suspended)
            {
                return IdentityErrors.Authentication.UserSuspended(user.Id.Value);
            }

            if (user.Status == UserStatus.Inactive)
            {
                return IdentityErrors.Authentication.UserInactive(user.Id.Value);
            }

            if (user.Status == UserStatus.Locked &&
                user.LockoutEndUtc.HasValue &&
                user.LockoutEndUtc.Value > nowUtc)
            {
                return IdentityErrors.Authentication.AccountLocked(user.Id.Value, user.LockoutEndUtc);
            }

            return null;
        }

        private async Task LogSuccessAsync(User user, string? sessionId, RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Success(
                user.TenantId,
                user.Id,
                "RefreshTokenSucceeded",
                "Authentication",
                "Refresh token rotated successfully.",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId,
                sessionId);

            await _auditLogRepository.AddAsync(entry, cancellationToken);
        }

        private async Task LogFailureAsync(
            TenantId? tenantId,
            UserId? userId,
            string? sessionId,
            RefreshTokenCommand request,
            string eventType,
            string description,
            string errorCode,
            CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Failure(
                tenantId,
                userId,
                eventType,
                "Authentication",
                description,
                errorCode,
                "Warning",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId,
                sessionId);

            await _auditLogRepository.AddAsync(entry, cancellationToken);
        }
    }
}


//namespace MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken
//{
//    public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<RefreshTokenCommandResponse>>
//    {
//        private readonly IUserRepository _userRepository;
//        private readonly IUserTokenRepository _userTokenRepository;
//        private readonly IAuditLogRepository _auditLogRepository;
//        private readonly IUserPermissionReader _permissionReader;
//        private readonly ITokenService _tokenService;
//        private readonly IUnitOfWork _unitOfWork;

//        public RefreshTokenCommandHandler(
//            IUserRepository userRepository,
//            IUserTokenRepository userTokenRepository,
//            IAuditLogRepository auditLogRepository,
//            IUserPermissionReader permissionReader,
//            ITokenService tokenService,
//            IUnitOfWork unitOfWork)
//        {
//            _userRepository = userRepository;
//            _userTokenRepository = userTokenRepository;
//            _auditLogRepository = auditLogRepository;
//            _permissionReader = permissionReader;
//            _tokenService = tokenService;
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<Result<RefreshTokenCommandResponse>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
//        {
//            if (string.IsNullOrWhiteSpace(request.RefreshToken))
//            {
//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
//            }

//            var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

//            var existingToken = await _userTokenRepository.GetByTokenHashAsync(
//                refreshTokenHash,
//                IdentityTokenTypes.RefreshToken,
//                cancellationToken);

//            if (existingToken is null)
//            {
//                await LogFailureAsync(
//                    tenantId: null,
//                    userId: null,
//                    sessionId: null,
//                    request: request,
//                    eventType: "RefreshTokenInvalid",
//                    description: "Refresh token was not found.",
//                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
//            }

//            if (existingToken.IsRevoked)
//            {
//                await HandleReuseDetectedAsync(existingToken, request, cancellationToken);

//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.Token.ReuseDetected());
//            }

//            if (existingToken.IsExpired)
//            {
//                await _unitOfWork.BeginTransactionAsync(cancellationToken);

//                try
//                {
//                    existingToken.Revoke(IdentityRevocationReasons.SecurityEvent);

//                    await _userTokenRepository.UpdateAsync(existingToken, cancellationToken);

//                    await LogFailureAsync(
//                        tenantId: null,
//                        userId: existingToken.UserId,
//                        sessionId: existingToken.SessionId,
//                        request: request,
//                        eventType: "RefreshTokenExpired",
//                        description: "Refresh token is expired.",
//                        errorCode: IdentityErrors.Token.Expired(
//                            IdentityTokenTypes.RefreshToken,
//                            existingToken.ExpiresAtUtc).Code,
//                        cancellationToken: cancellationToken);

//                    await _unitOfWork.CommitTransactionAsync(cancellationToken);
//                }
//                catch
//                {
//                    await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                    throw;
//                }

//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.Token.Expired(
//                        IdentityTokenTypes.RefreshToken,
//                        existingToken.ExpiresAtUtc));
//            }

//            if (!IsSameDevice(existingToken, request))
//            {
//                await HandleSuspiciousDeviceAsync(existingToken, request, cancellationToken);

//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
//            }

//            var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken);

//            if (user is null)
//            {
//                await LogFailureAsync(
//                    tenantId: null,
//                    userId: existingToken.UserId,
//                    sessionId: existingToken.SessionId,
//                    request: request,
//                    eventType: "RefreshTokenUserNotFound",
//                    description: "Refresh token belongs to a user that no longer exists.",
//                    errorCode: IdentityErrors.User.NotFound(existingToken.UserId.Value).Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Result.Failure<RefreshTokenCommandResponse>(
//                    IdentityErrors.User.NotFound(existingToken.UserId.Value));
//            }

//            var statusError = ValidateUserStatus(user);
//            if (statusError is not null)
//            {
//                await LogFailureAsync(
//                    tenantId: user.TenantId,
//                    userId: user.Id,
//                    sessionId: existingToken.SessionId,
//                    request: request,
//                    eventType: "RefreshTokenUserStatusInvalid",
//                    description: "Refresh token denied because user status is not allowed.",
//                    errorCode: statusError.Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.SaveChangesAsync(cancellationToken);

//                return Result.Failure<RefreshTokenCommandResponse>(statusError);
//            }

//            await _unitOfWork.BeginTransactionAsync(cancellationToken);

//            try
//            {
//                var roleIds = user.Roles
//                    .Select(x => x.RoleId)
//                    .Distinct()
//                    .ToArray();

//                var roles = await _permissionReader.GetRoleNamesAsync(roleIds, cancellationToken);
//                var permissions = await _permissionReader.GetPermissionsAsync(roleIds, cancellationToken);

//                var sessionId = existingToken.SessionId;

//                var tokenPair = _tokenService.GenerateTokenPair(
//                    new TokenGenerationContext(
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

//                var newRefreshTokenHash = _tokenService.HashRefreshToken(tokenPair.RefreshToken.Token);

//                var newRefreshToken = UserToken.Create(
//                    user.Id,
//                    IdentityTokenTypes.RefreshToken,
//                    newRefreshTokenHash,
//                    tokenPair.RefreshToken.ExpiresAtUtc,
//                    request.DeviceId ?? existingToken.DeviceId,
//                    existingToken.DeviceName,
//                    request.IpAddress,
//                    request.UserAgent,
//                    sessionId);

//                existingToken.ReplaceBy(newRefreshToken.Id, newRefreshTokenHash);

//                await _userTokenRepository.UpdateAsync(existingToken, cancellationToken);
//                await _userTokenRepository.AddAsync(newRefreshToken, cancellationToken);

//                await LogSuccessAsync(
//                    user,
//                    sessionId,
//                    request,
//                    cancellationToken);

//                await _unitOfWork.CommitTransactionAsync(cancellationToken);

//                return Result.Success(
//                    new RefreshTokenCommandResponse(
//                        tokenPair.AccessToken.Token,
//                        tokenPair.RefreshToken.Token,
//                        tokenPair.AccessToken.ExpiresAtUtc,
//                        tokenPair.RefreshToken.ExpiresAtUtc));
//            }
//            catch
//            {
//                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private async Task HandleReuseDetectedAsync(UserToken existingToken, RefreshTokenCommand request, CancellationToken cancellationToken)
//        {
//            await _unitOfWork.BeginTransactionAsync(cancellationToken);

//            try
//            {
//                if (!string.IsNullOrWhiteSpace(existingToken.SessionId))
//                {
//                    await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
//                        existingToken.UserId,
//                        existingToken.SessionId,
//                        IdentityRevocationReasons.RefreshTokenReuseDetected,
//                        cancellationToken);
//                }
//                else
//                {
//                    await _userTokenRepository.RevokeAllActiveRefreshTokensAsync(
//                        existingToken.UserId,
//                        IdentityRevocationReasons.RefreshTokenReuseDetected,
//                        cancellationToken);
//                }

//                await LogFailureAsync(
//                    tenantId: null,
//                    userId: existingToken.UserId,
//                    sessionId: existingToken.SessionId,
//                    request: request,
//                    eventType: "RefreshTokenReuseDetected",
//                    description: "Revoked refresh token was used again.",
//                    errorCode: IdentityErrors.Token.ReuseDetected().Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.CommitTransactionAsync(cancellationToken);
//            }
//            catch
//            {
//                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private async Task HandleSuspiciousDeviceAsync(UserToken existingToken, RefreshTokenCommand request, CancellationToken cancellationToken)
//        {
//            await _unitOfWork.BeginTransactionAsync(cancellationToken);

//            try
//            {
//                if (!string.IsNullOrWhiteSpace(existingToken.SessionId))
//                {
//                    await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
//                        existingToken.UserId,
//                        existingToken.SessionId,
//                        IdentityRevocationReasons.SecurityEvent,
//                        cancellationToken);
//                }

//                await LogFailureAsync(
//                    tenantId: null,
//                    userId: existingToken.UserId,
//                    sessionId: existingToken.SessionId,
//                    request: request,
//                    eventType: "RefreshTokenDeviceMismatch",
//                    description: "Refresh token was used from a different device.",
//                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.CommitTransactionAsync(cancellationToken);
//            }
//            catch
//            {
//                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private static bool IsSameDevice(UserToken token, RefreshTokenCommand request)
//        {
//            if (string.IsNullOrWhiteSpace(token.DeviceId))
//                return true;

//            if (string.IsNullOrWhiteSpace(request.DeviceId))
//                return true;

//            return string.Equals(
//                token.DeviceId,
//                request.DeviceId,
//                StringComparison.OrdinalIgnoreCase);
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

//        private async Task LogSuccessAsync(User user, string? sessionId, RefreshTokenCommand request, CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Success(
//                user.TenantId,
//                user.Id,
//                "RefreshTokenSucceeded",
//                "Authentication",
//                "Refresh token rotated successfully.",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId,
//                sessionId);

//            await _auditLogRepository.AddAsync(entry, cancellationToken);
//        }

//        private async Task LogFailureAsync(TenantId? tenantId, UserId? userId, string? sessionId, RefreshTokenCommand request,
//            string eventType, string description, string errorCode, CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Failure(
//                tenantId,
//                userId,
//                eventType,
//                "Authentication",
//                description,
//                errorCode,
//                "Warning",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId,
//                sessionId);

//            await _auditLogRepository.AddAsync(entry, cancellationToken);
//        }
//    }

//}

