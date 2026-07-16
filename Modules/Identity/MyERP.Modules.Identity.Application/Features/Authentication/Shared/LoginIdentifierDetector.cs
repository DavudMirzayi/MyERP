using System.Text.RegularExpressions;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Shared
{

    /// <summary>
    /// مسئول تشخیص نوع شناسه ورود کاربر است.
    /// شناسه می‌تواند ایمیل، شماره موبایل یا نام کاربری باشد.
    /// </summary>
    public static class LoginIdentifierDetector
    {
        /// <summary>
        /// الگوی ساده برای تشخیص ایمیل.
        /// این Regex برای تشخیص اولیه در Application Layer استفاده می‌شود،
        /// نه برای اعتبارسنجی کامل RFC.
        /// </summary>
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

        /// <summary>
        /// الگوی تشخیص شماره موبایل یا تلفن بین‌المللی.
        /// این الگو شماره‌هایی مانند +989121234567 یا 09121234567 را تشخیص می‌دهد.
        /// </summary>
        private static readonly Regex PhoneRegex = new(@"^\+?[0-9]{8,15}$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>
        /// نوع شناسه ورود را بر اساس مقدار واردشده توسط کاربر تشخیص می‌دهد.
        /// </summary>
        /// <param name="identifier">شناسه ورود واردشده توسط کاربر.</param>
        /// <returns>نوع شناسه ورود: ایمیل، شماره موبایل یا نام کاربری.</returns>
        public static LoginIdentifierType Detect(string identifier)
        {
            if (string.IsNullOrWhiteSpace(identifier))
            {
                return LoginIdentifierType.UserName;
            }

            var normalizedIdentifier = identifier.Trim();

            if (EmailRegex.IsMatch(normalizedIdentifier))
            {
                return LoginIdentifierType.Email;
            }

            if (PhoneRegex.IsMatch(normalizedIdentifier))
            {
                return LoginIdentifierType.MobileNumber;
            }

            return LoginIdentifierType.UserName;
        }

        private static bool LooksLikePhone(string value)
        {
            var cleaned = value.Replace(" ", string.Empty, StringComparison.Ordinal)
                .Replace("-", string.Empty, StringComparison.Ordinal)
                .Replace("(", string.Empty, StringComparison.Ordinal)
                .Replace(")", string.Empty, StringComparison.Ordinal);

            if (cleaned.StartsWith("+", StringComparison.Ordinal))
            {
                cleaned = cleaned[1..];
            }

            return cleaned.All(char.IsDigit);
        }
    }

}
