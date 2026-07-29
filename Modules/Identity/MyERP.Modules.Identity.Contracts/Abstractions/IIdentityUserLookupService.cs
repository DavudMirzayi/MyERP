using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IIdentityUserLookupService
    {

        Task<IReadOnlyCollection<UserSummaryDto>> GetAllUserAsync(CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetUserDetailsByIdAsync(Guid userId, CancellationToken cancellationToken = default);

        Task<UserDetailsDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetByMobileNumberAsync(string phone, CancellationToken cancellationToken = default);
        Task<UserDetailsDto?> GetByNationalCodeAsync(string nationalCode, CancellationToken cancellationToken = default);

        Task<bool> ExistsByIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<bool> ExistsByMobileNumberAsync(string phone, CancellationToken cancellationToken = default);
        Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNationalCodeAsync(string nationalCode, CancellationToken cancellationToken = default);

   //     Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default);



    }
}
