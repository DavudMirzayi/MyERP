
/// <summary>
/// اینترفیس پایه برای Integration Event ها.
/// Integration Event ها برای ارتباط بین ماژول‌های مختلف ERP از طریق MassTransit/RabbitMQ استفاده می‌شوند.
/// برخلاف Domain Event که درون یک Bounded Context است، Integration Event از مرز ماژول عبور می‌کند.
/// </summary>
/// 
namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{
    public interface IIntegrationEvent
    {
        Guid Id { get; }

        DateTime OccurredOnUtc { get; }

        /// <summary>نام ماژول مبدأ (مثال: "Inventory", "Sales")</summary>
        string SourceModule { get; }
    }
}
