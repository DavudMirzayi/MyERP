using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices
{
    internal sealed class GetUserByUserNameReadService : IGetUserByUserNameReadService
    {
        private readonly IdentityDbContext _dbContext;

        public GetUserByUserNameReadService(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<UserReadModel?> GetUserByUserNameAsync(UserName userName, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AsNoTracking().Where(x => x.UserName != null && x.UserName.Value == userName.Value)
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
