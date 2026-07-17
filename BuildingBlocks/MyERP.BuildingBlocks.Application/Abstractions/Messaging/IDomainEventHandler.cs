using MediatR;
using MyERP.BuildingBlocks.Domain.Primitives;
/// <summary>
/// اینترفیس Handler برای Domain Event ها.
/// Wrapper روی INotificationHandler مدیاتر برای یکپارچگی بیشتر با DDD.
/// Domain Event ها درون همان Bounded Context پردازش می‌شوند.
/// </summary>
/// 
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IDomainEventHandler<in TDomainEvent> : INotificationHandler<TDomainEvent> where TDomainEvent : DomainEvent
    {
    }
}
