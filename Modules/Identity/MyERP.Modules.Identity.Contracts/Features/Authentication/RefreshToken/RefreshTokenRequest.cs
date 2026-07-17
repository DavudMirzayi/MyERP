namespace MyERP.Modules.Identity.Contracts.Features.Authentication.RefreshToken
{
    public sealed record RefreshTokenRequest(string RefreshToken, string? DeviceId);
}
