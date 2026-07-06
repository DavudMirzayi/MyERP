
/// <summary>
/// سرویس دسترسی به Tenant جاری در Context درخواست.
/// 
/// این سرویس توسط Middleware مقداردهی می‌شود و در Application Layer
/// برای دسترسی به Tenant فعلی استفاده می‌شود.
/// </summary>
namespace MyERP.BuildingBlocks.Application.Abstractions.Tenancy
{
    public interface ITenantProvider
    {

        /// <summary>
        /// TenantId به صورت Guid خام — فقط وقتی HasTenant == true معتبر است.
        /// </summary>
        Guid TenantId { get; }

        /// <summary>
        /// دریافت TenantId کاربر فعلی از JWT Claim
        /// در صورت عدم وجود، Exception پرتاب می‌شود
        /// </summary>
        /// <returns>TenantId کاربر فعلی</returns>
        Guid GetCurrentTenantId();

        /// <summary>
        /// آیا Tenant در context جاری وجود دارد؟
        /// قبل از دسترسی به TenantId حتماً بررسی شود.
        /// </summary>
        bool HasTenant { get; }

        /// <summary>
        /// دریافت TenantId کاربر فعلی (اگر وجود دارد)
        /// </summary>
        /// <returns>TenantId یا null</returns>
        Guid? GetCurrentTenantIdOrDefault();

        /// <summary>
        /// تشخیص Tenant از روی شناسه کاربر (Email, UserName, PhoneNumber)
        /// برای Login قبل از صدور JWT استفاده می‌شود
        /// </summary>
        /// <param name="userIdentifier">Email یا UserName یا PhoneNumber</param>
        /// <param name="cancellationToken">توکن لغو</param>
        /// <returns>TenantId یافت شده یا null</returns>
        Task<Guid?> ResolveTenantFromUserIdentifierAsync(string userIdentifier, CancellationToken cancellationToken = default);
    }
}

