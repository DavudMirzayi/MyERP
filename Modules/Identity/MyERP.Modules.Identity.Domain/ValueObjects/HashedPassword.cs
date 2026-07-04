using MyERP.BuildingBlocks.Domain.Guards;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{

    public sealed class HashedPassword : ValueObject
    {
        public string Value { get; }

        private HashedPassword(string value) => Value = value;

        public static HashedPassword FromHash(string hash)
        {
            Guard.AgainstNullOrWhiteSpace(hash, nameof(hash));
            return new HashedPassword(hash);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
