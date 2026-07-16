using MyERP.BuildingBlocks.Domain.Exceptions;
using MyERP.BuildingBlocks.Domain.Rules;

// کلاس پایه برای تمام انتیتی های سیستم.
namespace MyERP.BuildingBlocks.Domain.Primitives
{
    public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        public TId Id { get; protected set; } = default!;

        #region Ctor

        protected Entity() { }

        protected Entity(TId id)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id), "شناسه‌ی Entity نمی‌تواند null باشد.");
        }

        #endregion

        protected void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
            {
                throw new BusinessRuleValidationException(rule);
            }
        }

        #region operators Equal & Not Equal  اپراتور تساوی و عدم تساوی برای مقایسه‌ی راحت‌تر دو انتیتی -- Operators

        public bool Equals(Entity<TId>? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (other.GetType() != GetType()) return false;
            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public override bool Equals(object? obj)
        {
            return obj is Entity<TId> entity && Equals(entity);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GetType(), Id);
        }

        public static bool operator == (Entity<TId>? left, Entity<TId>? right)
        {
            if (ReferenceEquals(left, right)) return true;
            if (left is null || right is null) return false;

            return left.Equals(right);
        }

        public static bool operator != (Entity<TId>? left, Entity<TId>? right)
        {
            return !(left == right);
        }

        #endregion
    }

}
//public override int GetHashCode() => EqualityComparer<TId>.Default.GetHashCode(Id) * 41;
