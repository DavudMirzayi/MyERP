using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Errors;

/// <summary>
/// Value Object برای شماره موبایل ایرانی.
/// 
/// قوانین:
///   - نمی‌تواند خالی باشد
///   - باید موبایل ایرانی باشد
///   - همیشه به فرمت +98XXXXXXXXXX ذخیره می‌شود
///   - ورودی می‌تواند با 0 یا +98 شروع شود
/// </summary>
namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    public sealed class MobileNumber : ValueObject
    {
        public string Value { get; }

        private MobileNumber(string value) => Value = value;

        /// <summary>
        /// ساخت PhoneNumber با نرمال‌سازی و اعتبارسنجی.
        /// ورودی‌های 09xxxxxxxxx و +989xxxxxxxxx هر دو پذیرفته می‌شوند.
        /// </summary>
        public static Result<MobileNumber> Create(string? number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return Result.Failure<MobileNumber>(IdentityDomainErrors.MobileNumber.Empty);

            // فقط ارقام و + را نگه می‌داریم
            var cleaned = new string(number.Where(c => char.IsDigit(c) || c == '+').ToArray());

            // نرمال‌سازی به فرمت +98
            if (cleaned.StartsWith("+98"))
            {
                // قبلاً نرمال است
            }
            else if (cleaned.StartsWith("98") && cleaned.Length == 12)
            {
                cleaned = "+" + cleaned;
            }
            else if (cleaned.StartsWith("0") && cleaned.Length == 11)
            {
                cleaned = "+98" + cleaned[1..];
            }
            else if (cleaned.Length == 10)
            {
                cleaned = "+98" + cleaned;
            }
            else
            {
                return Result.Failure<MobileNumber>(IdentityDomainErrors.MobileNumber.InvalidFormat);
            }

            // بررسی طول نهایی (+98 + 10 رقم = 13 کاراکتر)
            if (cleaned.Length != 13)
                return Result.Failure<MobileNumber>(IdentityDomainErrors.MobileNumber.InvalidFormat);

            // بررسی اینکه موبایل ایرانی باشد (+989x)
            if (!cleaned.StartsWith("+989"))
                return Result.Failure<MobileNumber>(IdentityDomainErrors.MobileNumber.InvalidIranianMobile);

            return Result.Success(new MobileNumber(cleaned));
        }

        /// <summary>
        /// ساخت بدون اعتبارسنجی — فقط برای seeding و بازسازی از دیتابیس.
        /// </summary>
        public static MobileNumber CreateWithoutValidation(string number) => new(number);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;

        public static implicit operator string(MobileNumber phoneNumber) => phoneNumber.Value;
    }
}

///// <summary>
///// شماره تلفن همراه با قابلیت ذخیره‌سازی فرمت‌شده.
///// </summary>
//public sealed class PhoneNumber : ValueObject
//{
//    /// <summary>
//    /// شماره به‌صورت E.164 (مثلاً +989123456789).
//    /// </summary>
//    public string Value { get; }

//    private PhoneNumber(string value) => Value = value;

//    public static PhoneNumber Create(string number)
//    {
//        if (string.IsNullOrWhiteSpace(number))
//            return Result.Failure<PhoneNumber>(IdentityDomainErrors.PhoneNumber.Empty);
//        //throw new ArgumentException("Phone number cannot be empty.", nameof(number));

//        // حذف فاصله‌ها و خط‌تیره‌ها
//        //   var cleaned = new string(number.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());
//        var cleaned = new string(number.Where(c => char.IsDigit(c) || c == '+').ToArray());

//        // اگر با +98 شروع نشده، اضافه کن
//        if (!cleaned.StartsWith("+98"))
//        {
//            // اگر با 0 شروع شده، حذفش کن
//            if (cleaned.StartsWith("0"))
//                cleaned = cleaned.Substring(1);

//            cleaned = "+98" + cleaned;
//        }

//        // فرمت نهایی: +989123456789 (13 کاراکتر)
//        if (cleaned.Length != 13)
//            return Result.Failure<PhoneNumber>(IdentityDomainErrors.PhoneNumber.InvalidFormat);

//        // شماره موبایل ایران باید با +989 شروع شود
//        if (!cleaned.StartsWith("+989"))
//            return Result.Failure<PhoneNumber>(IdentityDomainErrors.PhoneNumber.InvalidIranianMobile);

//        return new PhoneNumber(cleaned);
//    }

//    public static PhoneNumber CreateWithoutValidation(string number) => new(number);

//    protected override IEnumerable<object> GetEqualityComponents()
//    {
//        yield return Value;
//    }

//    public override string ToString() => Value;

//    public static implicit operator string(PhoneNumber phoneNumber) => phoneNumber.Value;

//}