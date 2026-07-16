using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Tokens;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Repositories;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RevokeToken
{
    public sealed class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, Result>
    {
        private readonly IUserTokenRepository _tokenRepository;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;

        public RevokeTokenCommandHandler(IUserTokenRepository tokenRepository, ITokenService tokenService, IUnitOfWork unitOfWork)
        {
            _tokenRepository = tokenRepository;
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            var hash = _tokenService.HashRefreshToken(request.RefreshToken);
            var token = await _tokenRepository.GetByTokenHashAsync(hash, "RefreshToken", cancellationToken);

            if (token is null || !token.IsActive(DateTime.UtcNow))
            {
                return Result.Failure(IdentityErrors.Token.Invalid("RefreshToken"));
            }

            token.Revoke(IdentityRevocationReasons.Logout, DateTime.UtcNow);
            await _tokenRepository.UpdateAsync(token, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
