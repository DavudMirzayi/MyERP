namespace MyERP.Modules.Identity.Domain.Enums
{

    /// <summary>
    /// وضعیت‌های مختلف یک کاربر در سیستم
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// کاربر ثبت‌نام کرده اما هنوز فعال نشده (منتظر تأیید ایمیل/موبایل)
        /// </summary>
        Inactive = 0,

        /// <summary>
        /// کاربر فعال و می‌تواند از سیستم استفاده کند
        /// </summary>
        Active = 1,

        /// <summary>
        /// کاربر به‌صورت موقت تعلیق شده (توسط ادمین یا سیستم)
        /// قابل بازگشت است
        /// </summary>
        Suspended = 2,

        /// <summary>
        /// کاربر به دلیل تلاش‌های ناموفق یا سیاست‌های امنیتی قفل شده
        /// نیاز به دخالت ادمین برای باز شدن دارد
        /// </summary>
        Locked = 3,

        /// <summary>
        /// کاربر به‌صورت نرم حذف شده (Soft Delete)
        /// داده‌ها نگهداری می‌شوند اما کاربر غیرفعال است
        /// </summary>
        Deleted = 4
    }

}
