namespace MyERP.Modules.Identity.Application.Models.Authentication
{
    public sealed record TokenPairResponse(AccessTokenResponse AccessToken, RefreshTokenResponse RefreshToken);
}
