using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<User?> GetByIdAsync(UserId userId, CancellationToken cancellationToken = default);
        Task<User?> GetByUserNameAsync(TenantId tenantId, string userName, CancellationToken cancellationToken = default);
        Task<User?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default);
        Task<User?> GetByPhoneNumberAsync(TenantId tenantId, PhoneNumber phone, CancellationToken cancellationToken = default);
        //--
        Task<bool> ExistsByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default);
        Task<bool> ExistsByPhoneAsync(TenantId tenantId, PhoneNumber phone, CancellationToken cancellationToken = default);
        Task<bool> ExistsByUserNameAsync(TenantId tenantId, UserName userName, CancellationToken cancellationToken = default);
        //--
        Task AddAsync(User user, CancellationToken cancellationToken = default);
        Task UpdateAsync(User user, CancellationToken cancellationToken = default);
        Task DeleteAsync(User user, CancellationToken cancellationToken = default);
    }
}
