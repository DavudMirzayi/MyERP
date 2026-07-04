namespace MyERP.Modules.Identity.Api.Features.Authentication.Logout
{
    public sealed record LogoutRequest(string? RefreshToken, string? SessionId, string? DeviceId);
}
