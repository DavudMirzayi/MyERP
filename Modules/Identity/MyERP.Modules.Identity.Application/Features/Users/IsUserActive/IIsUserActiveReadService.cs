using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Application.Features.Users.IsUserActive
{
    public interface IIsUserActiveReadService
    {
        Task<UserStatus?> GetUserStatusAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
