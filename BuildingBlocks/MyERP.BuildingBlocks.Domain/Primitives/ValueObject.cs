using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Primitives
{

    /// <summary>
    /// کلاس پایه برای تمام Value Object ها در DDD.
    /// Value Object برخلاف Entity هویت مستقل ندارد و تساوی آن
    /// بر اساس مقادیرش تعریف می‌شود.
    /// مثال: Money(100, "IRR) == Money(100, "IRR") → true
    /// Value Object ها باید Immutable باشند؛ یعنی پس از ساخته شدن تغییر نکنند.
    /// </summary>
    public abstract class ValueObject : IEquatable<ValueObject>
    {
        /// <summary>
        /// متد abstract که هر Value Object باید پیاده‌سازی کند.
        /// باید تمام فیلدهایی که در تساوی نقش دارند را برگرداند.
        /// </summary>
        protected abstract IEnumerable<object?> GetEqualityComponents();

        /// <inheritdoc/>
        public bool Equals(ValueObject? other)
        {
            if (other is null) return false;
            if (other.GetType() != GetType()) return false;
            return GetEqualityComponents()
                .SequenceEqual(other.GetEqualityComponents());
        }

        /// <inheritdoc/>
        public override bool Equals(object? obj) =>
            obj is ValueObject valueObject && Equals(valueObject);

        /// <inheritdoc/>
        public override int GetHashCode() =>
            GetEqualityComponents()
                .Select(x => x?.GetHashCode() ?? 0)
                .Aggregate((x, y) => x ^ y);

        /// <summary>
        /// اپراتور تساوی.
        /// </summary>
        public static bool operator ==(ValueObject? left, ValueObject? right) =>
            left is not null && right is not null && left.Equals(right);

        /// <summary>
        /// اپراتور عدم تساوی.
        /// </summary>
        public static bool operator !=(ValueObject? left, ValueObject? right) =>
            !(left == right);
    }

}
