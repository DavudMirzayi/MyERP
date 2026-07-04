using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MyERP.BuildingBlocks.Infrastructure.Messaging.Outbox
{

    /// <summary>
    /// Outbox Processor برای Integration Events.
    /// پیام‌های ذخیره‌شده در Outbox را می‌خواند و از طریق IEventBus منتشر می‌کند.
    /// این جداسازی تضمین می‌کند که پیام‌ها حتی در صورت خرابی RabbitMQ از دست نروند.
    /// </summary>
    //public sealed class OutboxIntegrationEventPublisher<TDbContext> : BackgroundService
    //    where TDbContext : DbContext
    //{
    //    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);
    //    private const int BatchSize = 20;

    //    private readonly IServiceScopeFactory _scopeFactory;
    //    private readonly ILogger<OutboxIntegrationEventPublisher<TDbContext>> _logger;

    //    public OutboxIntegrationEventPublisher(
    //        IServiceScopeFactory scopeFactory,
    //        ILogger<OutboxIntegrationEventPublisher<TDbContext>> logger)
    //    {
    //        _scopeFactory = scopeFactory;
    //        _logger = logger;
    //    }

    //    //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    //    //{
    //    //    while (!stoppingToken.IsCancellationRequested)
    //    //    {
    //    //        await ProcessPendingMessagesAsync(stoppingToken);
    //    //        await Task.Delay(Interval, stoppingToken);
    //    //    }
    //    //}

    //    //private async Task ProcessPendingMessagesAsync(CancellationToken cancellationToken)
    //    //{
    //    //    using var scope = _scopeFactory.CreateScope();
    //    //    var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();
    //    //    var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

    //    //    //var messages = await dbContext.Set<OutboxMessage>()
    //    //    //    .Where(m => m.ProcessedOnUtc == null && m.Error == null)
    //    //    //    .OrderBy(m => m.OccurredOnUtc)
    //    //    //    .Take(BatchSize)
    //    //    //    .ToListAsync(cancellationToken);

    //    //    //foreach (var message in messages)
    //    //    //{
    //    //    //    try
    //    //    //    {
    //    //    //        var eventType = Type.GetType(message.Type);
    //    //    //        if (eventType is null)
    //    //    //        {
    //    //    //            message.Error = $"Type not found: {message.Type}";
    //    //    //            continue;
    //    //    //        }

    //    //    //        var integrationEvent = JsonSerializer.Deserialize(message.Content, eventType)
    //    //    //            as IIntegrationEvent;

    //    //    //        if (integrationEvent is null)
    //    //    //        {
    //    //    //            message.Error = "Deserialization returned null.";
    //    //    //            continue;
    //    //    //        }

    //    //    //        // انتشار از طریق MassTransit
    //    //    //        await eventBus.PublishAsync(
    //    //    //            (dynamic)integrationEvent,
    //    //    //            cancellationToken);

    //    //    //        message.ProcessedOnUtc = DateTime.UtcNow;

    //    //    //        _logger.LogInformation(
    //    //    //            "Published outbox integration event {Type} | Id: {Id}",
    //    //    //            message.Type, message.Id);
    //    //    //    }
    //    //    //    catch (Exception ex)
    //    //    //    {
    //    //    //        message.Error = ex.Message;
    //    //    //        _logger.LogError(ex,
    //    //    //            "Failed to publish outbox integration event {Type} | Id: {Id}",
    //    //    //            message.Type, message.Id);
    //    //    //    }
    //    //    //}

    //    //    await dbContext.SaveChangesAsync(cancellationToken);
    //    //}
    //}

}
