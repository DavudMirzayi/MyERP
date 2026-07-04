using MassTransit;
using Microsoft.Extensions.Logging;

namespace MyERP.Infrastructure.Shared.Messaging
{

    /// <summary>
    /// کلاس پایه برای Consumer های Integration Event.
    /// خطاها را لاگ می‌کند و به MassTransit اجازه می‌دهد Retry/Dead-Letter را مدیریت کند.
    /// </summary>
    //public abstract class IntegrationEventConsumer<TEvent> : IConsumer<TEvent> where TEvent : class, IIntegrationEvent
    //{
    //    private readonly ILogger _logger;

    //    protected IntegrationEventConsumer(ILogger logger) => _logger = logger;

    //    public async Task Consume(ConsumeContext<TEvent> context)
    //    {
    //        var eventName = typeof(TEvent).Name;
    //        var eventId = context.Message.Id;

    //        _logger.LogInformation(
    //            "Processing integration event {EventName} | Id: {EventId} | Source: {Source}",
    //            eventName, eventId, context.Message.SourceModule);

    //        try
    //        {
    //            await HandleAsync(context.Message, context.CancellationToken);

    //            _logger.LogInformation(
    //                "Processed integration event {EventName} | Id: {EventId}",
    //                eventName, eventId);
    //        }
    //        catch (Exception ex)
    //        {
    //            _logger.LogError(ex,
    //                "Error processing integration event {EventName} | Id: {EventId}",
    //                eventName, eventId);

    //            // re-throw تا MassTransit بتواند Retry / Dead-Letter را مدیریت کند
    //            throw;
    //        }
    //    }

    //    protected abstract Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
    //}

}
