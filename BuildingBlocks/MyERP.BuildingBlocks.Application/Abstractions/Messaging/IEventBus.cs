/// <summary>
/// اینترفیس انتشار Integration Events بین ماژول‌ها / سرویس‌ها.
/// Application فقط با این اینترفیس کار می‌کند — پیاده‌سازی (MassTransit) در Infrastructure است.
/// </summary>
/// 
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IEventBus
    {
        Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default) where TEvent : class, IIntegrationEvent;

        Task PublishBatchAsync<TEvent>(IEnumerable<TEvent> integrationEvents, CancellationToken cancellationToken = default) where TEvent : class, IIntegrationEvent;
    }
}
