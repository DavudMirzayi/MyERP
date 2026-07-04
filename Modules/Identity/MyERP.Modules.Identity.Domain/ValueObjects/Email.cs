using MyERP.BuildingBlocks.Domain.Primitives;
using System.Text.RegularExpressions;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// ایمیل کاربر با اعتبارسنجی فرمت. در دامنه به‌صورت متن ساده نگهداری می‌شود
    /// و در لایه‌ی زیرساخت امکان رمزنگاری خواهد داشت.
    /// </summary>
    public sealed class Email : ValueObject
    {
        private static readonly Regex EmailPattern = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// رشته‌ی ایمیل نرمال‌شده.
        /// </summary>
        public string Value { get; }

        private Email(string value)
        {
            Value = value;
        }

        /// <summary>
        /// ایجاد ایمیل با اعمال نرمال‌سازی (تبدیل به حروف کوچک) و اعتبارسنجی.
        /// </summary>
        public static Email Create(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email address cannot be empty.", nameof(email));

            var normalized = email.Trim().ToLowerInvariant();
            if (!EmailPattern.IsMatch(normalized))
                throw new ArgumentException($"'{email}' is not a valid email address.", nameof(email));

            return new Email(normalized);
        }

        /// <summary>
        /// ایمیل معتبر نمونه (فقط برای تست و seed).
        /// </summary>
        public static Email CreateWithoutValidation(string email)
        {
            return new Email(email.ToLowerInvariant());
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;

        public static implicit operator string(Email email) => email.Value;
    }



    //public sealed class Email : ValueObject
    //{
    //    public string Value { get; }

    //    private Email(string value) => Value = value;

    //    public static Result<Email> Create(string email)
    //    {
    //        if (string.IsNullOrWhiteSpace(email))
    //            return Result.Failure<Email>(Error.Validation("Email.Empty", "Email cannot be empty."));

    //        //if (!Regex.IsMatch(email, RegexPatterns.Email))
    //        //    return Result.Failure<Email>(Error.Validation("Email.Invalid", "Email format is invalid."));

    //        return Result.Success(new Email(email.ToLowerInvariant()));
    //    }

    //    protected override IEnumerable<object> GetEqualityComponents()
    //    {
    //        yield return Value;
    //    }
    //}

    //public sealed class Email : ValueObject
    //{
    //	public string Value { get; }

    //	private Email() { }

    //	public Email(string value)
    //	{
    //		if (string.IsNullOrWhiteSpace(value))
    //			throw new Exception("Invalid email");

    //		Value = value.ToLower();
    //	}

    //	protected override IEnumerable<object> GetEqualityComponents()
    //	{
    //		yield return Value;
    //	}
    //}

    #region این پیاده سازی مورد استفاده قزار بگیرد


    //public sealed partial class Email : ValueObject
    //{
    //	// ۱. استفاده از Compiled Regex برای پرفورمنس بالا در حجم داده زیاد (ERP)
    //	[GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    //	private static partial Regex EmailRegex();

    //	public string Value { get; }

    //	// سازنده Private برای جلوگیری از ایجاد شیء نامعتبر و استفاده توسط ORM
    //	private Email(string value)
    //	{
    //		Value = value;
    //	}

    //	// ۲. متد کارخانه‌ای (Factory Method) با الگوی Result
    //	public static Result<Email> Create(string? email)
    //	{
    //		if (string.IsNullOrWhiteSpace(email))
    //			return Result.Failure<Email>("ایمیل نمی‌تواند خالی باشد.");

    //		string processedEmail = email.Trim().ToLowerInvariant();

    //		if (processedEmail.Length > 255)
    //			return Result.Failure<Email>("ایمیل طولانی‌تر از حد مجاز است.");

    //		if (!EmailRegex().IsMatch(processedEmail))
    //			return Result.Failure<Email>("فرمت ایمیل وارد شده صحیح نیست.");

    //		return Result.Success(new Email(processedEmail));
    //	}

    //	// ۳. متد کمکی برای تبدیل ضمنی به رشته (سهولت در کدنویسی)
    //	public static implicit operator string(Email email) => email.Value;

    //	public override string ToString() => Value;

    //	protected override IEnumerable<object> GetEqualityComponents()
    //	{
    //		yield return Value;
    //	}
    //}

    #endregion


}
