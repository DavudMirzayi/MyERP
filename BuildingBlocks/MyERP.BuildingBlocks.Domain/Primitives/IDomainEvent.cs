using MediatR;
/// <summary>
/// اینترفیس پایه برای تمام Domain Event ها.
/// Domain Event رویدادی است که در دامنه‌ی کسب‌وکار اتفاق افتاده
/// و سایر بخش‌های سیستم باید از آن مطلع شوند.
/// مثال: OrderPlaced، InvoiceCreated، UserRegistered
/// 
/// از INotification مدیاتور ارث می‌برد تا بتوان از MediatR
/// برای dispatch رویدادها استفاده کرد.
/// </summary>
namespace MyERP.BuildingBlocks.Domain.Primitives
{
    public interface IDomainEvent : INotification
    {
        Guid EventId { get; }

        DateTime OccurredOnUtc { get; }
    }
}
