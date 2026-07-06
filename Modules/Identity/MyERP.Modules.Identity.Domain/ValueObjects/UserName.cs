using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Errors;
using System.Text.RegularExpressions;

/// <summary>
/// Value Object برای نام کاربری.
/// 
/// قوانین:
///   - حداقل ۳ کاراکتر
///   - حداکثر ۵۰ کاراکتر
///   - فقط حروف، اعداد، underscore و hyphen
///   - همیشه به lowercase نرمال می‌شود
/// </summary>
namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    public sealed class UserName : ValueObject
    {
        private static readonly Regex ValidPattern = new(
            @"^[a-zA-Z0-9_-]+$",
            RegexOptions.Compiled);

        public const int MinLength = 3;
        public const int MaxLength = 50;

        public string Value { get; }

        private UserName(string value) => Value = value;

        public static Result<UserName> Create(string? userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return Result.Failure<UserName>(IdentityDomainErrors.UserName.Empty);

            var normalized = userName.Trim().ToLowerInvariant();

            if (normalized.Length < MinLength)
                return Result.Failure<UserName>(IdentityDomainErrors.UserName.TooShort);

            if (normalized.Length > MaxLength)
                return Result.Failure<UserName>(IdentityDomainErrors.UserName.TooLong);

            if (!ValidPattern.IsMatch(normalized))
                return Result.Failure<UserName>(IdentityDomainErrors.UserName.InvalidCharacters);

            return Result.Success(new UserName(normalized));
        }

        public static UserName CreateWithoutValidation(string userName) =>
            new(userName.Trim().ToLowerInvariant());

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value;

        public static implicit operator string(UserName userName) => userName.Value;
    }
}

//public sealed class UserName : ValueObject
//{
//    private const int MinLength = 3;
//    private const int MaxLength = 50;

//    public string Value { get; }

//    private UserName(string value)
//    {
//        Value = value;
//    }

//    public static UserName Create(string userName)
//    {
//        if (string.IsNullOrWhiteSpace(userName))
//            throw new ArgumentException("Username cannot be empty.", nameof(userName));

//        var normalized = userName.Trim().ToLowerInvariant();

//        if (normalized.Length < MinLength)
//            throw new ArgumentException($"Username must be at least {MinLength} characters.", nameof(userName));

//        if (normalized.Length > MaxLength)
//            throw new ArgumentException($"Username cannot exceed {MaxLength} characters.", nameof(userName));

//        if (!normalized.All(IsAllowedCharacter))
//            throw new ArgumentException("Username can contain only letters, digits, dot, underscore, and dash.", nameof(userName));

//        if (normalized.StartsWith('.') || normalized.StartsWith('_') || normalized.StartsWith('-') ||
//            normalized.EndsWith('.') || normalized.EndsWith('_') || normalized.EndsWith('-'))
//            throw new ArgumentException("Username cannot start or end with dot, underscore, or dash.", nameof(userName));

//        if (normalized.Contains("..") || normalized.Contains("__") || normalized.Contains("--"))
//            throw new ArgumentException("Username cannot contain repeated separators.", nameof(userName));

//        return new UserName(normalized);
//    }

//    public static UserName CreateWithoutValidation(string userName)
//    {
//        if (string.IsNullOrWhiteSpace(userName))
//            throw new ArgumentException("Username cannot be empty.", nameof(userName));

//        return new UserName(userName.Trim().ToLowerInvariant());
//    }

//    private static bool IsAllowedCharacter(char character)
//    {
//        return char.IsLetterOrDigit(character) ||
//               character == '.' ||
//               character == '_' ||
//               character == '-';
//    }

//    protected override IEnumerable<object> GetEqualityComponents()
//    {
//        yield return Value;
//    }

//    public override string ToString() => Value;

//    public static implicit operator string(UserName userName) => userName.Value;
//}
