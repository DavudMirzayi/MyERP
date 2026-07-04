
namespace MyERP.BuildingBlocks.Application.Abstractions.Tenancy
{
    /// <summary>
    /// سرویس دسترسی به Tenant جاری در Context درخواست.
    /// 
    /// این سرویس توسط Middleware مقداردهی می‌شود و در Application Layer
    /// برای دسترسی به Tenant فعلی استفاده می‌شود.
    /// </summary>
    public interface ITenantProvider
    {
        /// <summary>
        /// شناسه Tenant جاری.
        /// اگر Tenant در درخواست وجود نداشته باشد مقدار Guid.Empty خواهد بود.
        /// </summary>
        Guid TenantId { get; }

        /// <summary>
        /// آیا Tenant در Request وجود دارد یا خیر.
        /// </summary>
        bool HasTenant { get; }
    }
}

