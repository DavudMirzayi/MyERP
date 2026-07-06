using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    public sealed class FullName : ValueObject
        {
            public string FirstName { get; }
            public string LastName { get; }
            public string Full => $"{FirstName} {LastName}";

            private FullName(string firstName, string lastName)
            {
                FirstName = firstName.Trim();
                LastName = lastName.Trim();
            }

            public static Result<FullName> Create(string? firstName, string? lastName)
            {
                if (string.IsNullOrWhiteSpace(firstName))
                    return Result.Failure<FullName>(
                        AppError.Validation("Identity.FullName.FirstNameEmpty", "First name cannot be empty."));

                if (string.IsNullOrWhiteSpace(lastName))
                    return Result.Failure<FullName>(
                        AppError.Validation("Identity.FullName.LastNameEmpty", "Last name cannot be empty."));

                var trimmedFirst = firstName.Trim();
                var trimmedLast = lastName.Trim();

                if (trimmedFirst.Length > 100)
                    return Result.Failure<FullName>(
                        AppError.Validation("Identity.FullName.FirstNameTooLong", "First name exceeds 100 characters."));

                if (trimmedLast.Length > 100)
                    return Result.Failure<FullName>(
                        AppError.Validation("Identity.FullName.LastNameTooLong", "Last name exceeds 100 characters."));

                return Result.Success(new FullName(trimmedFirst, trimmedLast));
            }

            protected override IEnumerable<object> GetEqualityComponents()
            {
                yield return FirstName;
                yield return LastName;
            }

            public override string ToString() => Full;
        }

}
///// <summary>
///// نام و نام خانوادگی کاربر. یک Value Object تغییرناپذیر.
///// </summary>
//public sealed class FullName : ValueObject
//{
//    public string FirstName { get; }
//    public string LastName { get; }
//    public string Full => $"{FirstName} {LastName}";

//    public FullName(string firstName, string lastName)
//    {
//        // استفاده از متد موجود در Guard
//        Guard.AgainstNullOrWhiteSpace(firstName, nameof(firstName));
//        Guard.AgainstNullOrWhiteSpace(lastName, nameof(lastName));

//        if (firstName.Length > 100)
//            throw new ArgumentException("First name exceeds 100 characters.", nameof(firstName));
//        if (lastName.Length > 100)
//            throw new ArgumentException("Last name exceeds 100 characters.", nameof(lastName));

//        FirstName = firstName.Trim();
//        LastName = lastName.Trim();
//    }

//    public static FullName Create(string firstName, string lastName)
//    {
//        return new FullName(firstName, lastName);
//    }

//    protected override IEnumerable<object> GetEqualityComponents()
//    {
//        yield return FirstName;
//        yield return LastName;
//    }

//    public override string ToString() => Full;
//}