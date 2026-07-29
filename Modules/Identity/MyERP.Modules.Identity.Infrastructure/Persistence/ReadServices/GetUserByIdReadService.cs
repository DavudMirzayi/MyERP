using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Application.Features.Users.GetUserById;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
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

        public async Task<UserReadModel?> GetUserReadModelByIdAsync(UserId userId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Users.AsNoTracking().Where(x => x.Id.Value == userId.Value)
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

//public async Task<UserDetailsDto?> GetUserByIdAsync(UserId userId, CancellationToken cancellationToken = default)
//{
//    return await _dbContext.Users.AsNoTracking().Where(x => x.Id.Value == userId.Value)
//        .Select(x => new UserDetailsDto(
//                x.Id.Value,
//                x.TenantId.Value,
//                x.FirstName,
//                x.LastName,
//                x.FirstName + " " + x.LastName,
//                x.Email,
//                x.MobileNumber,
//                x.NationalCode,
//                x.UserName,
//                new UserStatusInfoDto(
//                    (UserStatusDto)(int)x.Status, // کست کردن Enum دامین به Enum قرارداد
//                    x.Status == UserStatus.Active ? "فعال" :
//                    x.Status == UserStatus.Inactive ? "غیرفعال" :
//                    x.Status == UserStatus.Suspended ? "تعلیق شده" :
//                    x.Status == UserStatus.Locked ? "مسدود" : "حذف شده"
//                ),
//                x.EmailConfirmed,
//                x.MobileConfirmed,
//                x.Roles.Select(ur => new UserRoleDto(ur.Role.Id.Value, ur.Role.Name)).ToList()
//            )).FirstOrDefaultAsync(cancellationToken);
//}

