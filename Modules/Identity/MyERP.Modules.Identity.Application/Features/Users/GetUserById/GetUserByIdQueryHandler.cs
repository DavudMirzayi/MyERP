using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Mapping;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    internal sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDetailsDto>
    {
        private readonly IGetUserByIdReadService _readService;
        private readonly IUserStatusLocalizer _localizer;

        public GetUserByIdQueryHandler(IGetUserByIdReadService readService, IUserStatusLocalizer localizer)
        {
            _readService = readService;
            _localizer = localizer;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            // دریافت اطلاعات خام از دیتابیس
            var userModel = await _readService.GetUserReadModelByIdAsync(request.UserId, cancellationToken);

            if (userModel is null)
                return Result.Failure<UserDetailsDto>(IdentityErrors.User.NotFound(request.UserId));

            //UserStatus ترجمه می‌شود
            var statusInfo = UserStatusMapper.ToStatusInfoDto(userModel.Status, _localizer);

            //DTO نهایی ساخته می‌شود
            return new UserDetailsDto(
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
        }
    }
}
