using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IIdentityUserLookupService
    {
        Task<UserSummaryDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetUserDetailsByIdAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<bool> ExistsByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default);

    }
}
