using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// اینترفیس Handler برای Integration Event ها.
    /// پیاده‌سازی توسط MassTransit Consumer انجام می‌شود.
    /// </summary>
    public interface IIntegrationEventHandler<in TIntegrationEvent>
        where TIntegrationEvent : IIntegrationEvent
    {
        Task Handle(TIntegrationEvent integrationEvent, CancellationToken cancellationToken);
    }

}
