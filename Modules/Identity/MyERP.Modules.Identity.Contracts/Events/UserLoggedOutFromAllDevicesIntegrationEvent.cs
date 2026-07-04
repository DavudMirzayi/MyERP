using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.Modules.Identity.Contracts.Events
{

    public record UserLoggedOutFromAllDevicesIntegrationEvent(Guid UserId, DateTime OccurredOnUtc) : IIntegrationEvent
    {
        public Guid Id => throw new NotImplementedException();

        public string SourceModule => throw new NotImplementedException();
    }
}
