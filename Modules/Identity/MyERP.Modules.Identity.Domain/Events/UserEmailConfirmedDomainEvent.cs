using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Events
{
    public sealed record UserEmailConfirmedDomainEvent(
        UserId UserId,
        Email Email,
        DateTime ConfirmedAtUtc) : DomainEvent;
}
