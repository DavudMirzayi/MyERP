using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Application.Mapping
{
    public static class UserStatusMapper
    {
        public static UserStatusDto ToDto(UserStatus domainStatus)
        {
            return domainStatus switch
            {
                UserStatus.Inactive => UserStatusDto.Inactive,
                UserStatus.Active => UserStatusDto.Active,
                UserStatus.Suspended => UserStatusDto.Suspended,
                UserStatus.Locked => UserStatusDto.Locked,
                UserStatus.Deleted => UserStatusDto.Deleted,
                _ => throw new ArgumentOutOfRangeException(nameof(domainStatus), domainStatus, null)
            };
        }

        public static UserStatusInfoDto ToStatusInfoDto(UserStatus domainStatus, IUserStatusLocalizer localizer)
        {
            var dtoEnum = ToDto(domainStatus);
            var localizedName = localizer.GetLocalizedName(dtoEnum);
            return new UserStatusInfoDto(dtoEnum, localizedName);
        }
    }
}
