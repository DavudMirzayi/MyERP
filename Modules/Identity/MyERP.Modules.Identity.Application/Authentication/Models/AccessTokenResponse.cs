
namespace MyERP.Modules.Identity.Application.Models.Authentication
{

    public sealed record AccessTokenResponse(string Token, string TokenType, DateTime ExpiresAtUtc, string JwtId);

}
