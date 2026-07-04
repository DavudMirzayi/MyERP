namespace MyERP.Modules.Identity.Application.Models.Authentication
{
    public sealed record RefreshTokenResult(string Token, DateTime ExpiresAtUtc);
}
