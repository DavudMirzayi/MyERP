using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName
{

    internal sealed class GetUserByUserNameQueryHandler : IQueryHandler<GetUserByUserNameQuery, UserDetailsDto>
    {
        private readonly IGetUserByUserNameReadService _readService;

        public GetUserByUserNameQueryHandler(IGetUserByUserNameReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByUserNameQuery request, CancellationToken cancellationToken)
        {
            var userNameResult = UserName.Create(request.UserName);

            if (userNameResult.IsFailure)
                return Result.Failure<UserDetailsDto>(userNameResult.Error);

            var user = await _readService.GetUserByUserNameAsync(userNameResult.Value, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFoundByUserName(request.UserName);

            return Result.Success(user);
        }
    }
}
