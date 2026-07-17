namespace MyERP.Modules.Identity.Contracts.Features.Authentication.Logout
{
    public sealed record LogoutRequest(string? RefreshToken, string? SessionId, string? DeviceId);
}
