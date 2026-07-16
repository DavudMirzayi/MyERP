using MassTransit;
using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Repositories
{
    public sealed class RoleRepository : IRoleRepository
    {
        private readonly IdentityDbContext _context;

        public RoleRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<Role>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Roles.ToListAsync(cancellationToken);

        }

        public async Task<Role?> GetByIdAsync(RoleId roleId, CancellationToken cancellationToken = default)
        {
            return await _context.Roles
                .Include(x => x.Permissions)
                .FirstOrDefaultAsync(x => x.Id == roleId, cancellationToken);
        }

        public async Task<Role?> GetByNameAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Roles
                .Include(x => x.Permissions)
                .FirstOrDefaultAsync(x => x.Name == roleName.ToLower(), cancellationToken);
        }

        public async Task<IReadOnlyCollection<Role>> GetByNamesAsync(IReadOnlyCollection<string> roleNames, CancellationToken cancellationToken = default)
        {
            if (roleNames.Count == 0)
            {
                return Array.Empty<Role>();
            }

            return await _context.Roles
                .Where(x => roleNames.Contains(x.Name))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsByNameAsync(string roleName, CancellationToken cancellationToken = default)
        {
            return await _context.Roles.AnyAsync(x => x.Name == roleName, cancellationToken);
        }

        public async Task AddAsync(Role role, CancellationToken cancellationToken = default)
        {
            await _context.Roles.AddAsync(role, cancellationToken);
        }

        public Task UpdateAsync(Role role, CancellationToken cancellationToken = default)
        {
            _context.Roles.Update(role);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Role role, CancellationToken cancellationToken = default)
        {
            _context.Roles.Remove(role);
            return Task.CompletedTask;
        }
    }

}
