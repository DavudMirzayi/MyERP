namespace MyERP.Modules.Identity.Application.Features.Authentication.Options
{

    /// <summary>
    /// تنظیمات سیاست رمز عبور.
    /// این کلاس برای اعمال قوانین امنیتی رمز عبور در Validatorها و Use Caseها استفاده می‌شود.
    /// </summary>
    public sealed class PasswordPolicyOptions
    {
        /// <summary>
        /// نام Section مربوط به تنظیمات Password Policy در appsettings.json.
        /// </summary>
        public const string SectionName = "PasswordPolicy";

        /// <summary>
        /// حداقل طول رمز عبور.
        /// مقدار پیشنهادی برای سیستم‌های Enterprise حداقل 8 یا 10 کاراکتر است.
        /// </summary>
        public int RequiredLength { get; init; } = 8;

        /// <summary>
        /// مشخص می‌کند آیا رمز عبور باید حداقل یک عدد داشته باشد یا نه.
        /// </summary>
        public bool RequireDigit { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا رمز عبور باید حداقل یک حرف کوچک داشته باشد یا نه.
        /// </summary>
        public bool RequireLowercase { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا رمز عبور باید حداقل یک حرف بزرگ داشته باشد یا نه.
        /// </summary>
        public bool RequireUppercase { get; init; } = true;

        /// <summary>
        /// مشخص می‌کند آیا رمز عبور باید حداقل یک کاراکتر غیرحرفی‌عددی داشته باشد یا نه.
        /// مثال: ! @ # $ %
        /// </summary>
        public bool RequireNonAlphanumeric { get; init; } = true;

        /// <summary>
        /// حداقل تعداد کاراکترهای متفاوت در رمز عبور.
        /// این گزینه جلوی رمزهایی مثل aaaaaaaa را می‌گیرد.
        /// </summary>
        public int RequiredUniqueChars { get; init; } = 4;
    }

}
