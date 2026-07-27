using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    internal sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDetailsDto>
    {
        private readonly IGetUserByIdReadService _readService;

        public GetUserByIdQueryHandler(IGetUserByIdReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _readService.GetAsync(request.UserId, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFound(request.UserId);

            return Result.Success(user);
        }
    }
}
