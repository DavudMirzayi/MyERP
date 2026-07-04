namespace MyERP.Modules.Identity.Application.Features.Authentication.Tokens
{

    /// <summary>
    /// Claim typeهای استاندارد و اختصاصی ماژول Identity.
    /// برای جلوگیری از Magic String در تولید و مصرف JWT.
    /// </summary>
    public static class IdentityClaimTypes
    {
        /// <summary>
        /// شناسه Tenant جاری.
        /// </summary>
        public const string TenantId = "tenant_id";

        /// <summary>
        /// Security stamp کاربر.
        /// </summary>
        public const string SecurityStamp = "security_stamp";

        /// <summary>
        /// شناسه یکتای JWT.
        /// معمولاً معادل jti است و برای سازگاری نگه داشته شده.
        /// </summary>
        public const string JwtId = "jti";

        /// <summary>
        /// نام کاربری.
        /// </summary>
        public const string UserName = "username";

        /// <summary>
        /// ایمیل.
        /// </summary>
        public const string Email = "email";

        /// <summary>
        /// شماره موبایل.
        /// </summary>
        public const string PhoneNumber = "phone_number";

        /// <summary>
        /// شناسه نشست جاری.
        /// </summary>
        public const string SessionId = "session_id";

        /// <summary>
        /// شناسه دستگاه.
        /// </summary>
        public const string DeviceId = "device_id";

        /// <summary>
        /// Permissionهای کاربر.
        /// چندبار تکرار می‌شود.
        /// </summary>
        public const string Permission = "permission";
    }

}
