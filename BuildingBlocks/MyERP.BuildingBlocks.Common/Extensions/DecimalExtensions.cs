namespace MyERP.BuildingBlocks.Common.Exceptions
{
    public static class DecimalExtensions
    {
        /// <summary>
        /// نمایش عدد بدون صفرهای اضافی بعد از اعشار
        /// مثال: 1500.00 → "1500" | 1500.50 → "1500.5" | 1500.53 → "1500.53"
        /// </summary>
        public static string ToCleanString(this decimal value)
            => value.ToString("G29");

        /// <summary>
        /// نمایش با جداکننده هزارگان و بدون صفر اضافی
        /// مثال: 1500000.50 → "1,500,000.5"
        /// </summary>
        public static string ToFormattedString(this decimal value, int maxDecimalPlaces = 6)
        {
            var format = value == Math.Floor(value)
                ? "N0"
                : $"0.{new string('#', maxDecimalPlaces)}";

            return value.ToString(format);
        }

        /// <summary>
        /// نمایش با جداکننده هزارگان فارسی
        /// مثال: 1500000.5 → "۱٬۵۰۰٬۰۰۰.۵"
        /// </summary>
        public static string ToPersianFormattedString(this decimal value, int maxDecimalPlaces = 6)
            => value.ToFormattedString(maxDecimalPlaces).ToPersianDigits();

        /// <summary>
        /// نمایش مبلغ با واحد پول
        /// مثال: 1500000 → "۱٬۵۰۰٬۰۰۰ ریال"
        /// </summary>
        public static string ToCurrencyString(this decimal value, string currencyUnit = "ریال", bool persianDigits = true)
        {
            var formatted = value.ToFormattedString(2);
            return persianDigits
                ? $"{formatted.ToPersianDigits()} {currencyUnit}"
                : $"{formatted} {currencyUnit}";
        }

        /// <summary>
        /// گرد کردن به تعداد رقم اعشار مشخص و حذف صفرهای اضافی
        /// مثال: 1.5000 → 1.5 | 1.0000 → 1
        /// </summary>
        public static decimal TrimDecimals(this decimal value, int maxDecimalPlaces = 6)
        {
            var rounded = Math.Round(value, maxDecimalPlaces, MidpointRounding.AwayFromZero);
            // حذف صفرهای trailing
            return rounded / 1.000000000000000000000000000000000m * 1m;
        }

        /// <summary>بررسی صفر بودن یا null</summary>
        public static bool IsNullOrZero(this decimal? value)
            => value is null or 0m;

        /// <summary>تبدیل به درصد</summary>
        public static string ToPercentString(this decimal value, int decimalPlaces = 2, bool persianDigits = false)
        {
            var format = decimalPlaces == 0 ? "0" : $"0.{new string('#', decimalPlaces)}";
            var result = $"{value.ToString(format)}%";
            return persianDigits ? result.ToPersianDigits() : result;
        }
    }

}
