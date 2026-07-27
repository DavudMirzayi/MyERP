using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices
{
    internal sealed class GetUserByNationalCodeReadService : IGetUserByNationalCodeReadService
    {
        private readonly IdentityDbContext _dbContext;

        public GetUserByNationalCodeReadService(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserDetailsDto?> GetUserByNationalCodeAsync(NationalCode nationalCode, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AsNoTracking()
                 .Where(x => x.NationalCode != null && x.NationalCode.Value == nationalCode.Value)
                .Select(x => new UserDetailsDto(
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
                    x.Roles.Select(ur => new UserRoleDto(ur.Role.Id.Value, ur.Role.Name)).ToList()
                )).SingleOrDefaultAsync(cancellationToken);
        }

    }
}
