using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices
{
    internal sealed class GetUserByEmailReadService : IGetUserByEmailReadService
    {
        private readonly IdentityDbContext _dbContext;

        public GetUserByEmailReadService(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserDetailsDto?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AsNoTracking().Where(x => x.Email != null && x.Email.Value == email.Value)
                .Select(x => new UserDetailsDto(
                        x.Id.Value,
                        x.TenantId.Value,
                        x.FirstName,
                        x.LastName,
                        x.FirstName + " " + x.LastName,
                        x.Email != null ? x.Email : null,
                        x.MobileNumber != null ? x.MobileNumber : null,
                        x.NationalCode != null ? x.NationalCode : null,
                        x.UserName != null ? x.UserName : null,
                        x.Status.ToString(),
                        x.EmailConfirmed,
                        x.MobileConfirmed,
                        x.Roles.Select(ur => new UserRoleDto(ur.Role.Id.Value, ur.Role.Name)).ToList()
                )).FirstOrDefaultAsync(cancellationToken);
        }

    }
}
