using MyERP.Modules.Identity.Application.Models.Authentication;

namespace MyERP.Modules.Identity.Application.Abstractions.Tokens
{
    public interface ITokenService
    {
        AccessTokenResult GenerateAccessToken(TokenGenerationContext context);

        RefreshTokenResult GenerateRefreshToken();

        TokenPairResult GenerateTokenPair(TokenGenerationContext context);

        string HashRefreshToken(string refreshToken);

        bool VerifyRefreshTokenHash(string refreshToken, string refreshTokenHash);

        DateTimeOffset GetAccessTokenExpiresAtUtc();

        DateTimeOffset GetRefreshTokenExpiresAtUtc();
    }
}
