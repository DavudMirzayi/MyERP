namespace MyERP.Modules.Identity.Domain.Entities
{


    /// <summary>
    /// نام نقش‌های استاندارد سیستم Identity.
    /// این کلاس برای جلوگیری از استفاده از Magic String در کد استفاده می‌شود.
    /// </summary>
    public static class RoleNames
    {
        /// <summary>
        /// نقش پیش‌فرض برای کاربران عادی سیستم.
        /// این نقش هنگام ثبت‌نام به‌صورت پیش‌فرض به کاربر اختصاص داده می‌شود.
        /// </summary>
        public const string User = "User";

        /// <summary>
        /// نقش مدیر سیستم.
        /// این نقش برای کاربران مدیریتی سطح بالا استفاده می‌شود.
        /// </summary>
        public const string Admin = "Admin";

        /// <summary>
        /// نقش مالک Tenant.
        /// در سناریوهای Multi-Tenant، معمولاً اولین کاربر Tenant این نقش را دارد.
        /// </summary>
        public const string TenantOwner = "TenantOwner";

        /// <summary>
        /// نقش مدیر Tenant.
        /// این نقش برای مدیریت کاربران، تنظیمات و منابع داخل یک Tenant استفاده می‌شود.
        /// </summary>
        public const string TenantAdmin = "TenantAdmin";
    }

}
