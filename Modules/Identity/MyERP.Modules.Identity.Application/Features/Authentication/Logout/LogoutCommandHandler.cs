using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Tokens;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Logout
{
    public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
    {
        private readonly IUserTokenRepository _userTokenRepository;
        private readonly IAuditLogRepository _auditLogRepository;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;

        public LogoutCommandHandler(
            IUserTokenRepository userTokenRepository,
            IAuditLogRepository auditLogRepository,
            ITokenService tokenService,
            IUnitOfWork unitOfWork)
        {
            _userTokenRepository = userTokenRepository;
            _auditLogRepository = auditLogRepository;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var nowUtc = DateTime.UtcNow;

            if (string.IsNullOrWhiteSpace(request.RefreshToken) &&
                string.IsNullOrWhiteSpace(request.SessionId))
            {
                return Result.Failure(
                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
            }

            UserToken? token = null;

            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

                token = await _userTokenRepository.GetByTokenHashAsync(
                    refreshTokenHash,
                    IdentityTokenTypes.RefreshToken,
                    cancellationToken);
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                if (token is not null)
                {
                    if (!string.IsNullOrWhiteSpace(token.SessionId))
                    {
                        await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
                            token.UserId,
                            token.SessionId,
                            IdentityRevocationReasons.Logout,
                            cancellationToken);
                    }
                    else if (!token.IsRevoked() && !token.IsExpired(DateTime.UtcNow))
                    {
                        token.Revoke(IdentityRevocationReasons.Logout, nowUtc);

                        await _userTokenRepository.UpdateAsync(token, cancellationToken);
                    }

                    await LogSuccessAsync(
                        userId: token.UserId,
                        sessionId: token.SessionId,
                        request: request,
                        cancellationToken: cancellationToken);

                    await _unitOfWork.CommitTransactionAsync(cancellationToken);

                    return Result.Success();
                }

                if (!string.IsNullOrWhiteSpace(request.SessionId))
                {
                    var sessionTokens = await _userTokenRepository.GetActiveBySessionIdAsync(
                        request.SessionId,
                        cancellationToken);

                    var sessionRefreshToken = sessionTokens
                        .FirstOrDefault(x => x.TokenType == UserTokenType.RefreshToken);

                    if (sessionRefreshToken is not null)
                    {
                        await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
                            sessionRefreshToken.UserId,
                            request.SessionId,
                            IdentityRevocationReasons.Logout,
                            cancellationToken);

                        await LogSuccessAsync(
                            userId: sessionRefreshToken.UserId,
                            sessionId: request.SessionId,
                            request: request,
                            cancellationToken: cancellationToken);

                        await _unitOfWork.CommitTransactionAsync(cancellationToken);

                        return Result.Success();
                    }
                }

                await LogFailureAsync(
                    userId: null,
                    sessionId: request.SessionId,
                    request: request,
                    eventType: "LogoutIgnored",
                    description: "No active session or refresh token was found to revoke.",
                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
                    cancellationToken: cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return Result.Success();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }

        private async Task LogSuccessAsync(
            UserId userId,
            string? sessionId,
            LogoutCommand request,
            CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Success(
                null,
                userId,
                "LogoutSucceeded",
                "Authentication",
                "User logged out successfully.",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId,
                sessionId);

            await _auditLogRepository.AddAsync(entry, cancellationToken);
        }

        private async Task LogFailureAsync(
            UserId? userId,
            string? sessionId,
            LogoutCommand request,
            string eventType,
            string description,
            string errorCode,
            CancellationToken cancellationToken)
        {
            var entry = AuditLogEntry.Failure(
                null,
                userId,
                eventType,
                "Authentication",
                description,
                errorCode,
                "Information",
                request.IpAddress,
                request.UserAgent,
                request.DeviceId,
                sessionId);

            await _auditLogRepository.AddAsync(entry, cancellationToken);
        }
    }
}


//namespace MyERP.Modules.Identity.Application.Features.Authentication.Logout
//{
//    public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
//    {
//        private readonly IUserTokenRepository _userTokenRepository;
//        private readonly IAuditLogRepository _auditLogRepository;
//        private readonly ITokenService _tokenService;
//        private readonly IUnitOfWork _unitOfWork;

//        public LogoutCommandHandler(
//            IUserTokenRepository userTokenRepository,
//            IAuditLogRepository auditLogRepository,
//            ITokenService tokenService,
//            IUnitOfWork unitOfWork)
//        {
//            _userTokenRepository = userTokenRepository;
//            _auditLogRepository = auditLogRepository;
//            _tokenService = tokenService;
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
//        {
//            if (string.IsNullOrWhiteSpace(request.RefreshToken) &&
//                string.IsNullOrWhiteSpace(request.SessionId))
//            {
//                return Result.Failure(
//                    IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken));
//            }

//            UserToken? token = null;

//            if (!string.IsNullOrWhiteSpace(request.RefreshToken))
//            {
//                var refreshTokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

//                token = await _userTokenRepository.GetByTokenHashAsync(
//                    refreshTokenHash,
//                    IdentityTokenTypes.RefreshToken,
//                    cancellationToken);
//            }

//            await _unitOfWork.BeginTransactionAsync(cancellationToken);

//            try
//            {
//                if (token is not null)
//                {
//                    if (!string.IsNullOrWhiteSpace(token.SessionId))
//                    {
//                        await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
//                            token.UserId,
//                            token.SessionId,
//                            IdentityRevocationReasons.Logout,
//                            cancellationToken);
//                    }
//                    else if (!token.IsRevoked && !token.IsExpired)
//                    {
//                        token.Revoke(IdentityRevocationReasons.Logout);

//                        await _userTokenRepository.UpdateAsync(token, cancellationToken);
//                    }

//                    await LogSuccessAsync(
//                        userId: token.UserId,
//                        sessionId: token.SessionId,
//                        request: request,
//                        cancellationToken: cancellationToken);

//                    await _unitOfWork.CommitTransactionAsync(cancellationToken);

//                    return Result.Success();
//                }

//                if (!string.IsNullOrWhiteSpace(request.SessionId))
//                {
//                    var sessionTokens = await _userTokenRepository.GetActiveBySessionIdAsync(
//                        request.SessionId,
//                        cancellationToken);

//                    var sessionRefreshToken = sessionTokens
//                        .FirstOrDefault(x => x.TokenType == IdentityTokenTypes.RefreshToken);

//                    if (sessionRefreshToken is not null)
//                    {
//                        await _userTokenRepository.RevokeActiveRefreshTokensBySessionAsync(
//                            sessionRefreshToken.UserId,
//                            request.SessionId,
//                            IdentityRevocationReasons.Logout,
//                            cancellationToken);

//                        await LogSuccessAsync(
//                            userId: sessionRefreshToken.UserId,
//                            sessionId: request.SessionId,
//                            request: request,
//                            cancellationToken: cancellationToken);

//                        await _unitOfWork.CommitTransactionAsync(cancellationToken);

//                        return Result.Success();
//                    }
//                }

//                await LogFailureAsync(
//                    userId: null,
//                    sessionId: request.SessionId,
//                    request: request,
//                    eventType: "LogoutIgnored",
//                    description: "No active session or refresh token was found to revoke.",
//                    errorCode: IdentityErrors.Token.Invalid(IdentityTokenTypes.RefreshToken).Code,
//                    cancellationToken: cancellationToken);

//                await _unitOfWork.CommitTransactionAsync(cancellationToken);

//                return Result.Success();
//            }
//            catch
//            {
//                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private async Task LogSuccessAsync(
//            UserId userId,
//            string? sessionId,
//            LogoutCommand request,
//            CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Success(
//                null,
//                userId,
//                "LogoutSucceeded",
//                "Authentication",
//                "User logged out successfully.",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId,
//                sessionId);

//            await _auditLogRepository.AddAsync(entry, cancellationToken);
//        }

//        private async Task LogFailureAsync(
//            UserId? userId,
//            string? sessionId,
//            LogoutCommand request,
//            string eventType,
//            string description,
//            string errorCode,
//            CancellationToken cancellationToken)
//        {
//            var entry = AuditLogEntry.Failure(
//                null,
//                userId,
//                eventType,
//                "Authentication",
//                description,
//                errorCode,
//                "Information",
//                request.IpAddress,
//                request.UserAgent,
//                request.DeviceId,
//                sessionId);

//            await _auditLogRepository.AddAsync(entry, cancellationToken);
//        }
//    }

//}
