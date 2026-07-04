using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{

    /// <summary>
    /// شماره تلفن همراه با قابلیت ذخیره‌سازی فرمت‌شده.
    /// </summary>
    public sealed class PhoneNumber : ValueObject
    {
        /// <summary>
        /// شماره به‌صورت E.164 (مثلاً +989123456789).
        /// </summary>
        public string Value { get; }

        private PhoneNumber(string value) => Value = value;

        public static PhoneNumber Create(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                throw new ArgumentException("Phone number cannot be empty.", nameof(number));

            // حذف فاصله‌ها و خط‌تیره‌ها
            var cleaned = new string(number.Where(c => !char.IsWhiteSpace(c) && c != '-').ToArray());

            // بررسی‌های بسیار ساده (برای حالات مختلف قابل توسعه است)
            if (cleaned.StartsWith("+98"))
            { /* 12 رقم بعد از +98 */
                if (cleaned.Length != 13)
                    throw new ArgumentException("Invalid Iranian mobile number length.");
            }
            else if (cleaned.StartsWith("09"))
            {
                cleaned = "+98" + cleaned.Substring(1);
            }
            else
            {
                // شماره‌های بین‌المللی: فعلاً فقط بررسی حداقل طول
                if (cleaned.Length < 7)
                    throw new ArgumentException("Phone number is too short.");
            }

            return new PhoneNumber(cleaned);
        }

        public static PhoneNumber CreateWithoutValidation(string number) => new(number);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;
    }

}
