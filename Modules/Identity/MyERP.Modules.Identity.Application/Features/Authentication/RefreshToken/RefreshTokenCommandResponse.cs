namespace MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken
{

    public sealed record RefreshTokenCommandResponse(
        string AccessToken,
        string RefreshToken,
        DateTimeOffset AccessTokenExpiresAtUtc,
        DateTimeOffset RefreshTokenExpiresAtUtc,
        string TokenType = "Bearer");
}
