using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Primitives
{

    /// <summary>
    /// کلاس پایه برای تمام Domain Event ها.
    /// مقادیر EventId و OccurredOn را به‌صورت خودکار مقداردهی می‌کند
    /// تا در هر Domain Event نیازی به تکرار این کد نباشد.
    /// </summary>
    public abstract record DomainEvent : IDomainEvent
    {
        /// <summary>
        /// شناسه‌ی منحصربه‌فرد این رویداد.
        /// از Guid.NewGuid استفاده می‌شود تا هر رویداد یک هویت مستقل داشته باشد.
        /// </summary>
        public Guid EventId { get; } = Guid.NewGuid();

        /// <summary>
        /// زمان دقیق وقوع رویداد به UTC.
        /// همیشه UTC ذخیره می‌شود تا مشکل timezone نداشته باشیم.
        /// </summary>
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
    }

}
