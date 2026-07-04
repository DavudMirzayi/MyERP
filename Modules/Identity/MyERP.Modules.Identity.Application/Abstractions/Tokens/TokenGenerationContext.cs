using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Abstractions.Tokens
{

    public sealed record TokenGenerationContext(
        UserId UserId,
        TenantId? TenantId,
        string Email,
        string? UserName,
        string SessionId,
        string? DeviceId,
        string SecurityStamp,
        IReadOnlyCollection<string> Roles,
        IReadOnlyCollection<string> Permissions);

}
