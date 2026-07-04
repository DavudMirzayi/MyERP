using MediatR;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// اینترفیس Handler برای Domain Event ها.
    /// Wrapper روی INotificationHandler مدیاتر برای یکپارچگی بیشتر با DDD.
    /// Domain Event ها درون همان Bounded Context پردازش می‌شوند.
    /// </summary>
    public interface IDomainEventHandler<in TDomainEvent> : INotificationHandler<TDomainEvent> where TDomainEvent : DomainEvent
    {
    }

}
