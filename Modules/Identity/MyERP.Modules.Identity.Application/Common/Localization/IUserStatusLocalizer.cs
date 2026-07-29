
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Common.Localization
{
    public interface IUserStatusLocalizer
    {
        string GetLocalizedName(UserStatusDto status);
    }
}
