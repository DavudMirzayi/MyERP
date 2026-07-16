namespace MyERP.Modules.Identity.Application.Models.Authentication
{
    public sealed record RefreshTokenResponse(string Token, DateTime ExpiresAtUtc);
}
