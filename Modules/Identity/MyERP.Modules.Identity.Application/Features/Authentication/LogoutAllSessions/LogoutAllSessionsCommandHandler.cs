using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Authentication.LogoutAllSessions
{

    public sealed class LogoutAllSessionsCommandHandler : IRequestHandler<LogoutAllSessionsCommand, Result>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IUserTokenRepository _tokenRepository;
        private readonly IAuditLogRepository _auditRepository;
        private readonly IUnitOfWork _unitOfWork;

        public LogoutAllSessionsCommandHandler(
            ICurrentUser currentUser,
            IUserTokenRepository tokenRepository,
            IAuditLogRepository auditRepository,
            IUnitOfWork unitOfWork)
        {
            _currentUser = currentUser;
            _tokenRepository = tokenRepository;
            _auditRepository = auditRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(LogoutAllSessionsCommand request, CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            {
                return Result.Failure(
                    IdentityErrors.Authentication.SessionExpired());
            }

            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                await _tokenRepository.RevokeAllActiveRefreshTokensAsync(
                    UserId.Create(_currentUser.UserId.Value),
                    IdentityRevocationReasons.LogoutAll,
                    cancellationToken);

                var entry = AuditLogEntry.Success(
                    TenantId.Create(_currentUser.UserId.Value),
                    UserId.Create(_currentUser.UserId.Value),
                    "LogoutAllSessionsSucceeded",
                    "Authentication",
                    "User logged out from all sessions successfully.",
                    request.IpAddress,
                    request.UserAgent,
                    request.DeviceId,
                    _currentUser.SessionId);

                await _auditRepository.AddAsync(entry, cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                return Result.Success();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }

}
