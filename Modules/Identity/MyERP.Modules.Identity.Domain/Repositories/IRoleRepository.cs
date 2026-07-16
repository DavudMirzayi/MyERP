using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Repositories
{
    public interface IRoleRepository
    {
        Task<IReadOnlyCollection<Role>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<Role?> GetByIdAsync(RoleId roleId, CancellationToken cancellationToken = default);
        Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default);
        Task<IReadOnlyCollection<Role>> GetByNamesAsync(IReadOnlyCollection<string> roleNames, CancellationToken cancellationToken = default);
        Task<bool> ExistsByNameAsync(string roleName, CancellationToken cancellationToken = default);
        Task AddAsync(Role role, CancellationToken cancellationToken = default);
        Task UpdateAsync(Role role, CancellationToken cancellationToken = default);
        Task DeleteAsync(Role role, CancellationToken cancellationToken = default);

    }
}
