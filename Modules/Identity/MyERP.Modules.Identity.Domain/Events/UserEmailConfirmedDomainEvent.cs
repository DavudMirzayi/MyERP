using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Events
{
    public sealed record UserEmailConfirmedDomainEvent(
        UserId UserId,
        TenantId TenantId,
        Email Email,
        DateTime ConfirmedAtUtc) : DomainEvent;
}
