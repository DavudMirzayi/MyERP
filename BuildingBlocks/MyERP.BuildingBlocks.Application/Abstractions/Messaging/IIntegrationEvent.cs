using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// اینترفیس پایه برای Integration Event ها.
    /// Integration Event ها برای ارتباط بین ماژول‌های مختلف ERP از طریق MassTransit/RabbitMQ استفاده می‌شوند.
    /// برخلاف Domain Event که درون یک Bounded Context است، Integration Event از مرز ماژول عبور می‌کند.
    /// </summary>
    public interface IIntegrationEvent
    {
        /// <summary>شناسه‌ی یکتای این Event</summary>
        Guid Id { get; }

        /// <summary>زمان وقوع Event به UTC</summary>
        DateTime OccurredOnUtc { get; }

        /// <summary>نام ماژول مبدأ (مثال: "Inventory", "Sales")</summary>
        string SourceModule { get; }
    }

}
