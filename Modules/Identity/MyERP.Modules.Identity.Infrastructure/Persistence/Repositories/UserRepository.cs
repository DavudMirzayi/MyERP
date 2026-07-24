using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Repositories
{
    public sealed class UserRepository : IUserRepository
    {
        private readonly IdentityDbContext _dbContext;

        public UserRepository(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyCollection<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.Include(u => u.Roles).ToListAsync(cancellationToken);
            
            // اگر نیاز به نمایش نقش‌ها در لیست نباشد
           // return await _dbContext.Users.ToListAsync(cancellationToken);

        }

        public async Task<User?> GetByIdAsync(UserId userId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);
        }

        public async Task<User?> GetByIdAsync(TenantId tenantId, Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Id == userId, cancellationToken);
        }

        public async Task<User?> GetByUserNameAsync(TenantId tenantId, string username, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.UserName == username, cancellationToken);
        }

        public async Task<User?> GetByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.Email == email, cancellationToken);
        }

        public async Task<User?> GetByMobileNumberAsync(TenantId tenantId, MobileNumber mobileNumber, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.MobileNumber == mobileNumber, cancellationToken);
        }

        public async Task<User?> GetByNationalCodeAsync(TenantId tenantId, string nationalCode, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users
                .Include(x => x.LoginMethods)
                .Include(x => x.Roles)
                .Include(x => x.MFADevices)
                .FirstOrDefaultAsync(x => x.TenantId == tenantId && x.NationalCode == nationalCode, cancellationToken);
        }


        public async Task<bool> ExistsByUserNameAsync(TenantId tenantId, UserName userName, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.UserName == userName, cancellationToken);
        }


        public async Task<bool> ExistsByEmailAsync(TenantId tenantId, Email email, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.Email == email, cancellationToken);
        }

        public async Task<bool> ExistsByMobileNumberAsync(TenantId tenantId, MobileNumber mobileNumber, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.MobileNumber == mobileNumber, cancellationToken);
        }

        public async Task<bool> ExistsByNationalCodeAsync(TenantId tenantId, string nationalCode, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AnyAsync(x => x.TenantId == tenantId && x.NationalCode == nationalCode, cancellationToken);
        }


        public async Task AddAsync(User user, CancellationToken cancellationToken = default)
        {
            await _dbContext.Users.AddAsync(user, cancellationToken);
        }

        public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            _dbContext.Users.Update(user);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(User user, CancellationToken cancellationToken = default)
        {
            _dbContext.Users.Remove(user);
            return Task.CompletedTask;
        }

        public async Task<List<User>> GetByIdsAsync(TenantId tenantId, IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.Where(x => x.TenantId == tenantId && userIds.Contains(x.Id)).ToListAsync(cancellationToken);
        }


    }

}
