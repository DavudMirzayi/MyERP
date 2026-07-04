namespace MyERP.BuildingBlocks.Common.Exceptions
{

    public static class StringExtensions
    {
        // جدول تبدیل حروف عربی به فارسی
        private static readonly Dictionary<char, char> ArabicToPersianMap = new()
    {
        { 'ك', 'ک' }, // ك عربی → ک فارسی
        { 'ي', 'ی' }, // ي عربی → ی فارسی
        { 'ى', 'ی' }, // ى الف مقصوره → ی فارسی
        { 'ة', 'ه' }, // ة تاء مربوطه → ه فارسی
        { 'ؤ', 'و' }, // ؤ → و
        { 'إ', 'ا' }, // إ → ا
        { 'أ', 'ا' }, // أ → ا
        { 'ئ', 'ی' }, // ئ → ی
        { '٠', '۰' }, // اعداد عربی → فارسی
        { '١', '۱' },
        { '٢', '۲' },
        { '٣', '۳' },
        { '٤', '۴' },
        { '٥', '۵' },
        { '٦', '۶' },
        { '٧', '۷' },
        { '٨', '۸' },
        { '٩', '۹' },
    };

        private static readonly Dictionary<char, char> EnglishToPersianDigitMap = new()
    {
        { '0', '۰' }, { '1', '۱' }, { '2', '۲' }, { '3', '۳' }, { '4', '۴' },
        { '5', '۵' }, { '6', '۶' }, { '7', '۷' }, { '8', '۸' }, { '9', '۹' },
    };

        private static readonly Dictionary<char, char> PersianToEnglishDigitMap = new()
    {
        { '۰', '0' }, { '۱', '1' }, { '۲', '2' }, { '۳', '3' }, { '۴', '4' },
        { '۵', '5' }, { '۶', '6' }, { '۷', '7' }, { '۸', '8' }, { '۹', '9' },
        { '٠', '0' }, { '١', '1' }, { '٢', '2' }, { '٣', '3' }, { '٤', '4' },
        { '٥', '5' }, { '٦', '6' }, { '٧', '7' }, { '٨', '8' }, { '٩', '9' },
    };

        /// <summary>نرمال‌سازی حروف عربی به فارسی</summary>
        public static string NormalizePersian(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            var result = new System.Text.StringBuilder(input.Length);
            foreach (var ch in input)
            {
                result.Append(ArabicToPersianMap.TryGetValue(ch, out var mapped) ? mapped : ch);
            }
            return result.ToString().Trim();
        }

        /// <summary>نرمال‌سازی و حذف فاصله‌های اضافی</summary>
        public static string NormalizeWhitespace(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return System.Text.RegularExpressions.Regex.Replace(input.Trim(), @"\s+", " ");
        }

        /// <summary>نرمال‌سازی کامل: عربی به فارسی + فاصله‌ها</summary>
        public static string FullNormalize(this string? input)
            => input.NormalizePersian().NormalizeWhitespace();

        /// <summary>تبدیل اعداد انگلیسی به فارسی</summary>
        public static string ToPersianDigits(this string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            var result = new System.Text.StringBuilder(input.Length);
            foreach (var ch in input)
            {
                result.Append(EnglishToPersianDigitMap.TryGetValue(ch, out var mapped) ? mapped : ch);
            }
            return result.ToString();
        }

        /// <summary>تبدیل اعداد فارسی/عربی به انگلیسی</summary>
        public static string ToEnglishDigits(this string? input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            var result = new System.Text.StringBuilder(input.Length);
            foreach (var ch in input)
            {
                result.Append(PersianToEnglishDigitMap.TryGetValue(ch, out var mapped) ? mapped : ch);
            }
            return result.ToString();
        }

        /// <summary>بررسی معتبر بودن شماره موبایل ایران</summary>
        public static bool IsValidIranianMobile(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            var normalized = input.ToEnglishDigits().Replace(" ", "").Replace("-", "");
            return System.Text.RegularExpressions.Regex.IsMatch(normalized, @"^(\+98|0098|0)?9[0-9]{9}$");
        }

        /// <summary>نرمال‌سازی شماره موبایل به فرمت 09XXXXXXXXX</summary>
        public static string NormalizeMobileNumber(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            var normalized = input.ToEnglishDigits().Replace(" ", "").Replace("-", "");
            if (normalized.StartsWith("+98")) return "0" + normalized[3..];
            if (normalized.StartsWith("0098")) return "0" + normalized[4..];
            if (normalized.StartsWith("9") && normalized.Length == 10) return "0" + normalized;
            return normalized;
        }

        /// <summary>بررسی معتبر بودن کد ملی</summary>
        public static bool IsValidNationalCode(this string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return false;
            var code = input.ToEnglishDigits().PadLeft(10, '0');
            if (code.Length != 10 || !code.All(char.IsDigit)) return false;
            if (code.Distinct().Count() == 1) return false; // مثل 1111111111

            var sum = 0;
            for (var i = 0; i < 9; i++)
                sum += (code[i] - '0') * (10 - i);

            var remainder = sum % 11;
            var checkDigit = code[9] - '0';
            return remainder < 2 ? checkDigit == remainder : checkDigit == 11 - remainder;
        }

        /// <summary>تبدیل null یا whitespace به null</summary>
        public static string? ToNullIfEmpty(this string? input)
            => string.IsNullOrWhiteSpace(input) ? null : input;

        /// <summary>Truncate با پشتیبانی از متن فارسی</summary>
        public static string Truncate(this string? input, int maxLength, string suffix = "...")
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (input.Length <= maxLength) return input;
            return string.Concat(input.AsSpan(0, maxLength - suffix.Length), suffix);
        }
    }

}
