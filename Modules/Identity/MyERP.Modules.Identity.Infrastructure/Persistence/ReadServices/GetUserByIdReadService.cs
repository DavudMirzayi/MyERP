using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Features.Users.GetUserById;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices
{
     internal sealed class GetUserByIdReadService : IGetUserByIdReadService
    {
        private readonly IdentityDbContext _dbContext;

        public GetUserByIdReadService(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<GetUserByIdQueryResponse?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var id = UserId.Create(userId);

            return await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == id)
                .Select(x => new GetUserByIdQueryResponse(
                    x.Id.Value,
                    x.TenantId.Value,
                    x.FullName.FirstName,
                    x.FullName.LastName,
                    x.FullName.FirstName + " " + x.FullName.LastName,
                    x.Email.Value,
                    x.MobileNumber != null ? x.MobileNumber.Value : null,
                    x.NationalCode != null ? x.NationalCode.Value : null,
                    x.UserName != null ? x.UserName.Value : null,
                    x.Status.ToString(),
                    x.EmailConfirmed,
                    x.MobileConfirmed,
                    x.Roles.Select(r => r.UserId.Value.ToString()).ToList()))
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
