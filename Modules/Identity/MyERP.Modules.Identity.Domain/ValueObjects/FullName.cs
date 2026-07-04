using MyERP.BuildingBlocks.Domain.Guards;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{

    /// <summary>
    /// نام و نام خانوادگی کاربر. یک Value Object تغییرناپذیر.
    /// </summary>
    public sealed class FullName : ValueObject
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string Full => $"{FirstName} {LastName}";

        public FullName(string firstName, string lastName)
        {
            // استفاده از متد موجود در Guard
            Guard.AgainstNullOrWhiteSpace(firstName, nameof(firstName));
            Guard.AgainstNullOrWhiteSpace(lastName, nameof(lastName));

            if (firstName.Length > 100)
                throw new ArgumentException("First name exceeds 100 characters.", nameof(firstName));
            if (lastName.Length > 100)
                throw new ArgumentException("Last name exceeds 100 characters.", nameof(lastName));

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
        }

        public static FullName Create(string firstName, string lastName)
        {
            return new FullName(firstName, lastName);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }

        public override string ToString() => Full;
    }



}
