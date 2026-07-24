namespace MyERP.Modules.Identity.Contracts.Features.DTOs
{
    public sealed record UserSummaryDto(
    Guid UserId,
    Guid TenantId,
    string FullName,
    string Email,
    string? UserName,
    string Status,
    bool EmailConfirmed,
    bool PhoneConfirmed)
    {
    }
}
