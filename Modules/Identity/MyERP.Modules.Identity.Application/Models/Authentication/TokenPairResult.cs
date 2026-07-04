namespace MyERP.Modules.Identity.Application.Models.Authentication
{
    public sealed record TokenPairResult(AccessTokenResult AccessToken, RefreshTokenResult RefreshToken);
}
