using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Features.Users.GetUserStatus;
using MyERP.Modules.Identity.Application.Features.Users.IsUserActive;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices
{
    internal sealed class UserStatusReadService : IIsUserActiveReadService, IGetUserStatusReadService
    {
        private readonly IdentityDbContext _dbContext;

        public UserStatusReadService(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserStatus?> GetUserStatusAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var result = await _dbContext.Users.AsNoTracking().Where(x => x.Id.Value == userId).Select(x => new { x.Status }).FirstOrDefaultAsync(cancellationToken);

            return result?.Status;
        }
    }
}
