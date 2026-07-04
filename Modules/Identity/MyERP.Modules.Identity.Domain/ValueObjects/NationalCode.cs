using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// کد ملی ایرانی به‌عنوان Value Object. اعتبارسنجی فرمت و الگوریتم.
    /// در زیرساخت رمزنگاری می‌شود.
    /// </summary>
    public sealed class NationalCode : ValueObject
    {
        /// <summary>
        /// رشته‌ی 10 رقمی کد ملی (بدون خط‌تیره).
        /// </summary>
        public string Value { get; }

        private NationalCode(string value)
        {
            Value = value;
        }

        /// <summary>
        /// ایجاد کد ملی با اعتبارسنجی ساختاری و رقم کنترلی.
        /// </summary>
        public static NationalCode Create(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("National code cannot be empty.", nameof(code));

            var trimmed = code.Trim().Replace("-", "").Replace(" ", "");
            if (trimmed.Length != 10 || !trimmed.All(char.IsDigit))
                throw new ArgumentException("National code must be exactly 10 digits.", nameof(code));

            // الگوریتم اعتبارسنجی رقم کنترلی
            if (!IsValidCheckDigit(trimmed))
                throw new ArgumentException("Invalid national code (check digit fails).", nameof(code));

            return new NationalCode(trimmed);
        }

        private static bool IsValidCheckDigit(string code)
        {
            var digits = code.Select(c => int.Parse(c.ToString())).ToArray();
            int sum = 0;
            for (int i = 0; i < 9; i++)
                sum += digits[i] * (10 - i);
            int remainder = sum % 11;
            int control = remainder < 2 ? remainder : 11 - remainder;
            return digits[9] == control;
            // ساده‌سازی: قبول می‌کنیم (برخی کدهای قدیمی ممکن است معتبر نباشند،
            // می‌توان در آینده بهبود داد)
        }

        /// <summary>
        /// ایجاد نمونه بدون اعتبارسنجی (فقط برای Migration و تست).
        /// </summary>
        public static NationalCode CreateWithoutValidation(string code) => new(code);

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;

        public static implicit operator string(NationalCode code) => code.Value;
    }

}
