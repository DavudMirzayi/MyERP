namespace MyERP.Modules.Identity.Api.Features.Authentication.RefreshToken
{
    public sealed record RefreshTokenRequest(string RefreshToken, string? DeviceId);
}
