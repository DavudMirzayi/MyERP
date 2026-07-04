namespace MyERP.Modules.Identity.Application.Features.Users.GetMySessions
{
    public sealed record MySessionResponse(Guid TokenId, string? DeviceName, string? IpAddress, string? UserAgent,
        DateTime CreatedAtUtc, DateTime ExpiresAtUtc, bool IsCurrentSession);
}
