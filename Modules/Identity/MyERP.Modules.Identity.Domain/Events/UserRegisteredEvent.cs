using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Domain.DomainEvents
{
    public sealed record UserRegisteredEvent(Guid UserId, string Email, string DisplayName) : DomainEvent;

    public sealed record UserActivatedEvent(Guid UserId) : DomainEvent;

    public sealed record UserDeactivatedEvent(Guid UserId) : DomainEvent;

    public sealed record UserLockedOutEvent(Guid UserId, DateTime LockedUntil) : DomainEvent;

    public sealed record PasswordChangedEvent(Guid UserId) : DomainEvent;


}
