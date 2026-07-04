using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Primitives
{

      /// <summary>
    /// اینترفیس پایه برای تمام Domain Event ها.
    /// Domain Event رویدادی است که در دامنه‌ی کسب‌وکار اتفاق افتاده
    /// و سایر بخش‌های سیستم باید از آن مطلع شوند.
    /// مثال: OrderPlaced، InvoiceCreated، UserRegistered
    /// 
    /// از INotification مدیاتور ارث می‌برد تا بتوان از MediatR
    /// برای dispatch رویدادها استفاده کرد.
    /// </summary>
    public interface IDomainEvent : INotification
    {
        /// <summary>
        /// شناسه‌ی منحصربه‌فرد رویداد.
        /// برای جلوگیری از پردازش مجدد (Idempotency) استفاده می‌شود.
        /// </summary>
        Guid EventId { get; }

        /// <summary>
        /// زمان وقوع رویداد.
        /// برای ترتیب‌بندی و Audit استفاده می‌شود.
        /// </summary>
        DateTime OccurredOnUtc { get; }
    }

}
