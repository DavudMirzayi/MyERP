
namespace MyERP.Modules.Identity.Application.Models.Authentication
{

    public sealed record AccessTokenResult(string Token, string TokenType, DateTime ExpiresAtUtc, string JwtId);

}
