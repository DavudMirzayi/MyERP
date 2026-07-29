using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Mapping;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber
{
    internal sealed class GetUserByMobileNumberQueryHandler : IQueryHandler<GetUserByMobileNumberQuery, UserDetailsDto>
    {
        private readonly IGetUserByMobileNumberReadService _readService;
        private readonly IUserStatusLocalizer _localizer;

        public GetUserByMobileNumberQueryHandler(IGetUserByMobileNumberReadService readService, IUserStatusLocalizer localizer)
        {
            _readService = readService;
            _localizer = localizer;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByMobileNumberQuery request, CancellationToken cancellationToken)
        {
            var mobileNumberResult = MobileNumber.Create(request.MobileNumber);

            if (mobileNumberResult.IsFailure)
                return Result.Failure<UserDetailsDto>(mobileNumberResult.Error);

            var userModel = await _readService.GetUserByMobileNumberAsync(mobileNumberResult.Value, cancellationToken);

            if (userModel is null)
                return IdentityErrors.User.NotFoundByUserName(request.MobileNumber);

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
