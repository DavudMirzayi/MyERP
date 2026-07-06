namespace MyERP.Modules.Identity.Domain.Enums
{

    /// <summary>
    /// روش‌های مختلف احراز هویت که کاربر می‌تواند استفاده کند
    /// </summary>
    public enum AuthenticationMethodType
    {
        /// <summary>
        /// احراز هویت با نام کاربری و رمز عبور
        /// </summary>
        Password = 1,

        /// <summary>
        /// احراز هویت از طریق سرویس‌های شخص ثالث (Google, Microsoft, Apple)
        /// </summary>
        OAuth = 2,

        /// <summary>
        /// احراز هویت بدون رمز عبور از طریق لینک مجیک ارسال شده به ایمیل
        /// </summary>
        MagicLink = 3,

        /// <summary>
        /// احراز هویت از طریق کد تأیید ارسال شده به موبایل
        /// </summary>
        Sms = 4,

        /// <summary>
        /// احراز هویت دو مرحله‌ای با استفاده از برنامه‌های Authenticator (Google Authenticator, Authy)
        /// </summary>
        Totp = 5,

        /// <summary>
        /// احراز هویت بیومتریک (اثر انگشت، تشخیص چهره) برای موبایل/وب
        /// </summary>
        Biometric = 6
    }


}
