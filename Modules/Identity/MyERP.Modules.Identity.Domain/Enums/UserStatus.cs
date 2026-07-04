namespace MyERP.Modules.Identity.Domain.Enums
{

    /// <summary>
    /// وضعیت کلی حساب کاربری.
    /// </summary>
    public enum UserStatus
    {
        /// <summary>حساب غیرفعال (هنوز فعال نشده)</summary>
        Inactive = 0,
        /// <summary>حساب فعال و قابل استفاده</summary>
        Active = 1,
        /// <summary>حساب قفل‌شده به دلیل تلاش‌های ناموفق</summary>
        Locked = 2,
        /// <summary>حساب تعلیق‌شده توسط مدیر سیستم</summary>
        Suspended = 3,
        /// <summary>حساب تعلیق‌شده توسط مدیر سیستم</summary>
        Deleted = 4
    }

}
