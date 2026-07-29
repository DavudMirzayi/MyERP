using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Mapping;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail
{
    internal sealed class GetUserByEmailQueryHandler : IQueryHandler<GetUserByEmailQuery, UserDetailsDto>
    {
        private readonly IGetUserByEmailReadService _readService;
        private readonly IUserStatusLocalizer _localizer;

        public GetUserByEmailQueryHandler(IGetUserByEmailReadService readService, IUserStatusLocalizer localizer)
        {
            _readService = readService;
            _localizer = localizer;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
        {
            var emailResult = Email.Create(request.Email);

            if (emailResult.IsFailure)
                return Result.Failure<UserDetailsDto>(emailResult.Error);

            var userModel = await _readService.GetUserByEmailAsync(emailResult.Value, cancellationToken);

            if (userModel is null)
                return IdentityErrors.User.NotFoundByUserName(request.Email);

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
