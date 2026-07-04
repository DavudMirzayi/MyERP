namespace MyERP.Modules.Identity.Api.Features.Authentication.Login
{
    public sealed record LoginResponse(Guid UserId, string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, DateTime RefreshTokenExpiresAt, bool MfaRequired);
}
