namespace MyERP.Modules.Identity.Application.Constants
{
    /// <summary>
    /// نام رویدادهای Audit مربوط به ماژول Identity.
    /// این ثابت‌ها برای ثبت لاگ‌های امنیتی و رفتاری کاربر استفاده می‌شوند.
    /// </summary>
    public static class IdentityAuditEventNames
    {
        /// <summary>
        /// زمانی ثبت می‌شود که یک کاربر جدید در سیستم ایجاد شود.
        /// </summary>
        public const string UserRegistered = "Identity.UserRegistered";

        /// <summary>
        /// زمانی ثبت می‌شود که ورود کاربر با موفقیت انجام شود.
        /// </summary>
        public const string LoginSucceeded = "Identity.LoginSucceeded";

        /// <summary>
        /// زمانی ثبت می‌شود که ورود کاربر ناموفق باشد.
        /// دلایل احتمالی: رمز اشتباه، کاربر یافت نشد، حساب غیرفعال و غیره.
        /// </summary>
        public const string LoginFailed = "Identity.LoginFailed";

        /// <summary>
        /// زمانی ثبت می‌شود که حساب کاربر به دلیل تلاش‌های ناموفق بیش از حد قفل شود.
        /// </summary>
        public const string AccountLocked = "Identity.AccountLocked";

        /// <summary>
        /// زمانی ثبت می‌شود که Refresh Token برای کاربر صادر شود.
        /// </summary>
        public const string RefreshTokenIssued = "Identity.RefreshTokenIssued";

        /// <summary>
        /// زمانی ثبت می‌شود که Refresh Token قدیمی با Refresh Token جدید جایگزین شود.
        /// این رویداد در Refresh Token Rotation استفاده می‌شود.
        /// </summary>
        public const string RefreshTokenRotated = "Identity.RefreshTokenRotated";

        /// <summary>
        /// زمانی ثبت می‌شود که کاربر از سیستم خارج شود.
        /// </summary>
        public const string Logout = "Identity.Logout";

        /// <summary>
        /// زمانی ثبت می‌شود که رمز عبور کاربر تغییر کند.
        /// </summary>
        public const string PasswordChanged = "Identity.PasswordChanged";

        /// <summary>
        /// زمانی ثبت می‌شود که Security Stamp کاربر تغییر کند.
        /// تغییر Security Stamp باعث بی‌اعتبار شدن توکن‌های قبلی می‌شود.
        /// </summary>
        public const string SecurityStampChanged = "Identity.SecurityStampChanged";

        /// <summary>
        /// زمانی ثبت می‌شود که ایمیل کاربر تایید شود.
        /// </summary>
        public const string EmailConfirmed = "Identity.EmailConfirmed";

        /// <summary>
        /// زمانی ثبت می‌شود که شماره موبایل کاربر تایید شود.
        /// </summary>
        public const string PhoneNumberConfirmed = "Identity.PhoneNumberConfirmed";
    }

}
