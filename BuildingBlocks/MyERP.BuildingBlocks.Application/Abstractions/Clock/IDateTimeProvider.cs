namespace MyERP.BuildingBlocks.Application.Abstractions.Clock
{

    /// <summary>
    /// اینترفیس سرویس تاریخ و زمان.
    /// استفاده از این سرویس به‌جای DateTime.Now مستقیم، تست‌پذیری را افزایش می‌دهد.
    /// پیاده‌سازی از DNTPersianUtils برای تقویم شمسی استفاده می‌کند.
    /// </summary>
    public interface IDateTimeProvider
    {
        /// <summary>زمان جاری به UTC</summary>
        DateTime UtcNow { get; }

        /// <summary>زمان جاری به وقت ایران (IRST = UTC+3:30)</summary>
        DateTime IranNow { get; }

        /// <summary>تاریخ جاری شمسی به فرمت yyyy/MM/dd</summary>
        string PersianDateNow { get; }

        /// <summary>تبدیل DateTime میلادی به تاریخ شمسی</summary>
        string ToPersianDate(DateTime dateTime);

        /// <summary>تبدیل تاریخ شمسی به DateTime میلادی</summary>
        DateTime FromPersianDate(string persianDate);

        /// <summary>تبدیل DateTime به رشته‌ی فارسی کامل (مثال: ۱۴۰۳/۰۳/۱۵ ۱۴:۳۰)</summary>
        string ToFullPersianDateTime(DateTime dateTime);
    }

}
