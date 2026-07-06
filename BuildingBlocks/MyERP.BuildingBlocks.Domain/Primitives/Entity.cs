using MyERP.BuildingBlocks.Domain.Exceptions;
using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.BuildingBlocks.Domain.Primitives
{
    // کلاس پایه برای تمام انتیتی های سیستم.
    public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        public TId Id { get; protected set; } = default!;

        #region Ctor

        protected Entity() { }

        protected Entity(TId id)
        {
            if (id is null)
                throw new ArgumentNullException(nameof(id), "شناسه‌ی Entity نمی‌تواند null باشد.");

            Id = id;
        }

        #endregion

        private List<IDomainEvent> _domainEvents;

        /// <summary>
        /// Domain events occurred.
        /// </summary>
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents?.AsReadOnly();

        public void ClearDomainEvents()
        {
            _domainEvents?.Clear();
        }

        /// <summary>
        /// Add domain event.
        /// </summary>
        /// <param name="domainEvent">Domain event.</param>
        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents ??= [];

            this._domainEvents.Add(domainEvent);
        }

        protected void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
            {
                throw new BusinessRuleValidationException(rule);
            }
        }

        public override int GetHashCode() => EqualityComparer<TId>.Default.GetHashCode(Id) * 41;


        #region operators Equal & Not Equal -- Operators


        /// <summary>
        /// بررسی تساوی دو انتیتی بر اساس آیدی.
        /// دو انتیتی با آیدی یکسان، یک موجودیت هستند صرف‌نظر از مقادیر دیگرشان
        /// </summary>
        public bool Equals(Entity<TId>? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (other.GetType() != GetType()) return false;
            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public override bool Equals(object? obj) => obj is Entity<TId> entity && Equals(entity);

        // اپراتور تساوی برای مقایسه‌ی راحت‌تر دو انتیتی
        public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => left is not null && right is not null && left.Equals(right);

        // اپراتور عدم تساوی.  
        public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);


        #endregion
    }

}
