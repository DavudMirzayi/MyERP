namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// اینترفیس انتشار Integration Events بین ماژول‌ها / سرویس‌ها.
    /// Application فقط با این اینترفیس کار می‌کند — پیاده‌سازی (MassTransit) در Infrastructure است.
    /// </summary>
    public interface IEventBus
    {
        /// <summary>انتشار یک Integration Event</summary>
        Task PublishAsync<TEvent>(
            TEvent integrationEvent,
            CancellationToken cancellationToken = default)
            where TEvent : class, IIntegrationEvent;

        /// <summary>انتشار چند Integration Event به‌صورت یکجا</summary>
        Task PublishBatchAsync<TEvent>(
            IEnumerable<TEvent> integrationEvents,
            CancellationToken cancellationToken = default)
            where TEvent : class, IIntegrationEvent;
    }

}
