namespace MyERP.Modules.Identity.Application.Features.Authentication.Shared
{

    /// <summary>
    /// نوع شناسه‌ای که کاربر برای ورود به سیستم وارد کرده است.
    /// کاربر می‌تواند با ایمیل، شماره موبایل یا نام کاربری وارد شود.
    /// </summary>
    public enum LoginIdentifierType
    {
        /// <summary>
        /// شناسه ورود از نوع ایمیل است.
        /// مثال: user@example.com
        /// </summary>
        Email = 1,

        /// <summary>
        /// شناسه ورود از نوع شماره موبایل است.
        /// مثال: +989121234567
        /// </summary>
        PhoneNumber = 2,

        /// <summary>
        /// شناسه ورود از نوع نام کاربری است.
        /// مثال: ali.rezaei
        /// </summary>
        UserName = 3
    }

}
