namespace MyERP.Modules.Identity.Application.Features.Authentication.Options
{

    /// <summary>
    /// تنظیمات امنیتی ماژول Identity.
    /// این کلاس از طریق Options Pattern از appsettings خوانده می‌شود
    /// و برای کنترل سیاست‌هایی مثل Lockout، عمر توکن‌ها و الزام تایید ایمیل استفاده می‌شود.
    /// </summary>
    public sealed class IdentitySecurityOptions
    {
        /// <summary>
        /// نام Section مربوط به این تنظیمات در فایل appsettings.json.
        /// برای مثال:
        /// "IdentitySecurity": { ... }
        /// </summary>
        public const string SectionName = "IdentitySecurity";

        /// <summary>
        /// حداکثر تعداد تلاش ناموفق برای ورود قبل از قفل شدن حساب کاربری.
        /// مقدار پیشنهادی Enterprise معمولاً 5 است.
        /// </summary>
        public int MaxFailedAccessAttempts { get; init; } = 5;

        /// <summary>
        /// مدت زمان قفل بودن حساب کاربری بر حسب دقیقه.
        /// بعد از رسیدن کاربر به حداکثر تلاش ناموفق، حساب به این مدت قفل می‌شود.
        /// </summary>
        public int LockoutMinutes { get; init; } = 15;

        /// <summary>
        /// مشخص می‌کند آیا مکانیزم Lockout فعال باشد یا نه.
        /// اگر false باشد، تلاش‌های ناموفق ثبت می‌شوند ولی حساب قفل نمی‌شود.
        /// </summary>
        public bool EnableLockout { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا کاربر برای ورود باید ایمیل خود را تایید کرده باشد یا نه.
        /// در سیستم‌های Enterprise بهتر است true باشد.
        /// </summary>
        public bool RequireConfirmedEmail { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا کاربر برای ورود باید شماره موبایل خود را تایید کرده باشد یا نه.
        /// فعلاً false در نظر گرفته می‌شود چون فعال‌سازی اصلی از طریق ایمیل است.
        /// </summary>
        public bool RequireConfirmedPhoneNumber { get; init; } = false;

        /// <summary>
        /// مدت اعتبار Access Token بر حسب دقیقه.
        /// Access Token باید کوتاه‌عمر باشد تا در صورت سرقت، ریسک امنیتی کاهش یابد.
        /// مقدار پیشنهادی: 15 دقیقه.
        /// </summary>
        public int AccessTokenExpirationMinutes { get; init; } = 15;

        /// <summary>
        /// مدت اعتبار Refresh Token بر حسب روز.
        /// Refresh Token در دیتابیس به‌صورت Hash شده ذخیره می‌شود.
        /// مقدار پیشنهادی: 30 روز.
        /// </summary>
        public int RefreshTokenExpirationDays { get; init; } = 30;

        /// <summary>
        /// مشخص می‌کند آیا بعد از Login موفق، FailedAccessCount کاربر ریست شود یا نه.
        /// معمولاً باید true باشد.
        /// </summary>
        public bool ResetFailedAccessAttemptsOnSuccessfulLogin { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا هنگام تغییر رمز عبور، همه Refresh Tokenهای فعال کاربر باطل شوند یا نه.
        /// برای امنیت Enterprise بهتر است true باشد.
        /// </summary>
        public bool RevokeRefreshTokensOnPasswordChange { get; init; } = true;

        //  مقدارش باید یک هش معتبر تولیدشده توسط همان پسوردهشر باشد، نه یک استرینگ معمولی
        public string FakePasswordHash { get; init; } = default!;

        //در appsettings.json
//        "IdentitySecurity": {
//  "MaxFailedAccessAttempts": 5,
//  "LockoutMinutes": 15,
//  "EnableLockout": true,
//  "RequireConfirmedEmail": true,
//  "RequireConfirmedPhoneNumber": false,
//  "FakePasswordHash": "PBKDF2$..."
//}


    }

}
