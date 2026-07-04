namespace MyERP.Infrastructure.Shared.Messaging
{

    /// <summary>
    /// پیاده‌سازی IEventBus با MassTransit.
    /// تمام وابستگی به MassTransit اینجا محصور شده.
    /// </summary>
    //public sealed class MassTransitEventBus : IEventBus
    //{
    //    //private readonly IPublishEndpoint _publishEndpoint;

    //    //public MassTransitEventBus(IPublishEndpoint publishEndpoint) =>
    //    //    _publishEndpoint = publishEndpoint;

    //    //public Task PublishAsync<TEvent>(
    //    //    TEvent integrationEvent,
    //    //    CancellationToken cancellationToken = default)
    //    //    where TEvent : class, IIntegrationEvent =>
    //    //    _publishEndpoint.Publish(integrationEvent, cancellationToken);

    //    //public async Task PublishBatchAsync<TEvent>(
    //    //    IEnumerable<TEvent> integrationEvents,
    //    //    CancellationToken cancellationToken = default)
    //    //    where TEvent : class, IIntegrationEvent
    //    //{
    //    //    // انتشار موازی برای بهبود throughput
    //    //    var tasks = integrationEvents
    //    //        .Select(e => _publishEndpoint.Publish(e, cancellationToken));

    //    //    await Task.WhenAll(tasks);
    //    //}
    //    Task IEventBus.PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken)
    //    {
    //        throw new NotImplementedException();
    //    }

    //    Task IEventBus.PublishBatchAsync<TEvent>(IEnumerable<TEvent> integrationEvents, CancellationToken cancellationToken)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}

}
