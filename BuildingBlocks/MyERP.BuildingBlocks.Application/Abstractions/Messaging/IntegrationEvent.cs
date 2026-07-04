using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// کلاس پایه برای تمام Integration Event ها.
    /// ماژول‌های ERP باید Integration Event های خود را از این کلاس ارث ببرند.
    /// </summary>
    public abstract class IntegrationEvent : IIntegrationEvent
    {
        public Guid Id { get; } = Guid.CreateVersion7();
        public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
        public abstract string SourceModule { get; }
    }

}
