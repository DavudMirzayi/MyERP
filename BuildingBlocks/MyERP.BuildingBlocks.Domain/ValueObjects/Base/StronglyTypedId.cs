using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Domain.ValueObjects.Base
{
    /// <summary>
    /// کلاس پایه‌ای برای تمام شناسه‌های مقداری که از Guid استفاده می‌کنند.
    /// این کلاس عملیات تساوی و تولید Guid v7 را کپسوله می‌کند.
    /// </summary>
    public abstract class StronglyTypedId : ValueObject
    {
        /// <summary>
        /// مقدار خام Guid
        /// </summary>
        public Guid Value { get; }

        protected StronglyTypedId(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("Identifier cannot be empty GUID.", nameof(value));
            Value = value;
        }

        /// <summary>
        /// تولید یک شناسهٔ جدید با Guid نسخه ۷
        /// </summary>
        protected static Guid NewId() => Guid.CreateVersion7();

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public override string ToString() => Value.ToString();

        // عملگرهای ضمنی برای سهولت سریالایزیشن
        public static implicit operator Guid(StronglyTypedId id) => id.Value;
    }

}
