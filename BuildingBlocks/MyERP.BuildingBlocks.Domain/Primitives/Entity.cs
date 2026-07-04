namespace MyERP.BuildingBlocks.Domain.Primitives
{

    /// <summary>
    /// کلاس پایه برای تمام Entity های سیستم.
    /// در DDD هر Entity دارای یک هویت منحصربه‌فرد (Id) است که آن را از سایر
    /// Entity ها متمایز می‌کند، حتی اگر تمام مقادیر دیگرش یکسان باشند.
    /// Generic بودن TId این امکان را می‌دهد که از Guid، int، long یا Ulid استفاده شود.
    /// </summary>
    /// <typeparam name="TId">نوع شناسه‌ی Entity</typeparam>
    public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        /// <summary>
        /// شناسه‌ی منحصربه‌فرد Entity.
        /// این مقدار هویت اصلی شیء را تعریف می‌کند و نباید تغییر کند.
        /// </summary>
        public TId Id { get; protected set; } = default!;

        /// <summary>
        /// سازنده‌ی پیش‌فرض برای استفاده توسط EF Core و Serializer ها.
        /// EF Core برای بازسازی Entity از دیتابیس به این سازنده نیاز دارد.
        /// </summary>
        protected Entity() { }

        /// <summary>
        /// سازنده‌ی اصلی که Id را دریافت می‌کند.
        /// </summary>
        /// <param name="id">شناسه‌ی Entity</param>
        protected Entity(TId id)
        {
            if (id is null)
                throw new ArgumentNullException(nameof(id), "شناسه‌ی Entity نمی‌تواند null باشد.");

            Id = id;
        }

        /// <summary>
        /// بررسی تساوی دو Entity بر اساس Id.
        /// دو Entity با Id یکسان، یک موجودیت هستند صرف‌نظر از مقادیر دیگرشان.
        /// </summary>
        public bool Equals(Entity<TId>? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            if (other.GetType() != GetType()) return false;
            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) => obj is Entity<TId> entity && Equals(entity);

        /// <inheritdoc/>
        public override int GetHashCode() => EqualityComparer<TId>.Default.GetHashCode(Id) * 41;

        /// <summary>
        /// اپراتور تساوی برای مقایسه‌ی راحت‌تر دو Entity.
        /// </summary>
        public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => left is not null && right is not null && left.Equals(right);

        /// <summary>
        /// اپراتور عدم تساوی.
        /// </summary>
        public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !(left == right);
    }

}
