using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Common.ReadModels;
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

        public async Task<UserReadModel?> GetUserByNationalCodeAsync(NationalCode nationalCode, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AsNoTracking().Where(x => x.NationalCode != null && x.NationalCode.Value == nationalCode.Value)
                .Select(x => new UserReadModel(
                    x.Id,
                    x.TenantId,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.MobileNumber,
                    x.NationalCode,
                    x.UserName,
                    x.Status, // مقدار خام انام از دیتابیس
                    x.EmailConfirmed,
                    x.MobileConfirmed,
                    x.Roles.Select(ur => new UserRoleDto(ur.Role.Id.Value, ur.Role.Name)).ToList()
                      )).FirstOrDefaultAsync(cancellationToken);
        }

    }
}
