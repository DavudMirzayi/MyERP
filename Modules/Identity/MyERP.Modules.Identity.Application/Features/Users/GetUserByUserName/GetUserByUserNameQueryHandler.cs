using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Mapping;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName
{

    internal sealed class GetUserByUserNameQueryHandler : IQueryHandler<GetUserByUserNameQuery, UserDetailsDto>
    {
        private readonly IGetUserByUserNameReadService _readService;
        private readonly IUserStatusLocalizer _localizer;

        public GetUserByUserNameQueryHandler(IGetUserByUserNameReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByUserNameQuery request, CancellationToken cancellationToken)
        {
            var userNameResult = UserName.Create(request.UserName);

            if (userNameResult.IsFailure)
                return Result.Failure<UserDetailsDto>(userNameResult.Error);

            var userModel = await _readService.GetUserByUserNameAsync(userNameResult.Value, cancellationToken);

            if (userModel is null)
                return IdentityErrors.User.NotFoundByUserName(request.UserName);

            var statusInfo = UserStatusMapper.ToStatusInfoDto(userModel.Status, _localizer);

            var user = new UserDetailsDto(
                    userModel.Id.Value,
                    userModel.TenantId.Value,
                    userModel.FirstName,
                    userModel.LastName,
                    userModel.FirstName + " " + userModel.LastName,
                    userModel.Email,
                    userModel.MobileNumber,
                    userModel.NationalCode,
                    userModel.UserName,
                    statusInfo,
                    userModel.EmailConfirmed,
                    userModel.MobileConfirmed,
                    userModel.Roles
                );

            return Result.Success(user);
        }
    }
}
