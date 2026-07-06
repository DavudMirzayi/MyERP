using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Errors;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// Value Object برای کد ملی ایرانی.
    /// قوانین:
    ///   - دقیقاً ۱۰ رقم
    ///   - همه ارقام یکسان نباشند (مثل ۰۰۰۰)
    ///   - رقم کنترل (checksum) معتبر باشد
    /// </summary>
    public sealed class NationalCode : ValueObject
    {
        public string Value { get; }

        private NationalCode(string value) => Value = value;

        /// <summary>
        /// ساخت NationalCode با اعتبارسنجی کامل الگوریتم ایران.
        /// </summary>
        public static Result<NationalCode> Create(string? code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Result.Failure<NationalCode>(IdentityDomainErrors.NationalCode.Empty);

            // فقط ارقام را نگه می‌داریم و به۱۰ رقم pad می‌کنیم
            var digits = new string(code.Where(char.IsDigit).ToArray()).PadLeft(10, '0');

            if (digits.Length != 10)
                return Result.Failure<NationalCode>(IdentityDomainErrors.NationalCode.InvalidFormat);

            // بررسی ارقام تکراری (مثل 0000000000، 111111111، ...)
            if (digits.Distinct().Count() == 1)
                return Result.Failure<NationalCode>(IdentityDomainErrors.NationalCode.RepetitiveDigits);

            // اعتبارسنجی checksum الگوریتم کد ملی ایران
            if (!IsValidChecksum(digits))
                return Result.Failure<NationalCode>(IdentityDomainErrors.NationalCode.InvalidChecksum);

            return Result.Success(new NationalCode(digits));
        }

        /// <summary>
        /// ساخت بدون اعتبارسنجی — فقط برای seeding و بازسازی از دیتابیس.
        /// </summary>
        public static NationalCode CreateWithoutValidation(string code) => new(code);

        /// <summary>
        /// الگوریتم اعتبارسنجی checksum کد ملی ایران.
        /// رقم آخر باید باقیمانده‌ی محاسبه‌ی زیر برابر باشد.
        /// </summary>
        private static bool IsValidChecksum(string digits)
        {
            var sum = 0;
            for (var i = 0; i < 9; i++)
                sum += (digits[i] - '0') * (10 - i);

            var remainder = sum % 11;
            var checkDigit = digits[9] - '0';

            return remainder < 2
                ? checkDigit == remainder
                : checkDigit == 11 - remainder;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;

        public static implicit operator string(NationalCode code) => code.Value;
    }



}

///// <summary>
///// کد ملی ایرانی به‌عنوان Value Object. اعتبارسنجی فرمت و الگوریتم.
///// در زیرساخت رمزنگاری می‌شود.
///// </summary>
//public sealed class NationalCode : ValueObject
//{
//    /// <summary>
//    /// رشته‌ی 10 رقمی کد ملی (بدون خط‌تیره).
//    /// </summary>
//    public string Value { get; }

//    private NationalCode(string value)
//    {
//        Value = value;
//    }

//    /// <summary>
//    /// ایجاد کد ملی با اعتبارسنجی ساختاری و رقم کنترلی.
//    /// </summary>
//    public static NationalCode Create(string code)
//    {
//        if (string.IsNullOrWhiteSpace(code))
//            throw new ArgumentException("National code cannot be empty.", nameof(code));

//        var trimmed = code.Trim().Replace("-", "").Replace(" ", "");
//        if (trimmed.Length != 10 || !trimmed.All(char.IsDigit))
//            throw new ArgumentException("National code must be exactly 10 digits.", nameof(code));

//        // الگوریتم اعتبارسنجی رقم کنترلی
//        if (!IsValidCheckDigit(trimmed))
//            throw new ArgumentException("Invalid national code (check digit fails).", nameof(code));

//        return new NationalCode(trimmed);
//    }

//    private static bool IsValidCheckDigit(string code)
//    {
//        var digits = code.Select(c => int.Parse(c.ToString())).ToArray();
//        int sum = 0;
//        for (int i = 0; i < 9; i++)
//            sum += digits[i] * (10 - i);
//        int remainder = sum % 11;
//        int control = remainder < 2 ? remainder : 11 - remainder;
//        return digits[9] == control;
//        // ساده‌سازی: قبول می‌کنیم (برخی کدهای قدیمی ممکن است معتبر نباشند،
//        // می‌توان در آینده بهبود داد)
//    }

//    /// <summary>
//    /// ایجاد نمونه بدون اعتبارسنجی (فقط برای Migration و تست).
//    /// </summary>
//    public static NationalCode CreateWithoutValidation(string code) => new(code);

//    protected override IEnumerable<object> GetEqualityComponents()
//    {
//        yield return Value;
//    }

//    public override string ToString() => Value;

//    public static implicit operator string(NationalCode code) => code.Value;
//}