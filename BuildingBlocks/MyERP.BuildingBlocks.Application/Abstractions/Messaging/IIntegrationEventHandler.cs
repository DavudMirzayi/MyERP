/// <summary>
/// اینترفیس Handler برای Integration Event ها.
/// پیاده‌سازی توسط MassTransit Consumer انجام می‌شود.
/// </summary>
/// 
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IIntegrationEventHandler<in TIntegrationEvent> where TIntegrationEvent : IIntegrationEvent
    {
        Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken);
    }
}
