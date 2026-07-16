using MyERP.Modules.Identity.Application.Models.Authentication;

namespace MyERP.Modules.Identity.Application.Abstractions.Tokens
{
    public interface ITokenService
    {
        AccessTokenResponse GenerateAccessToken(TokenGenerationContext context);

        RefreshTokenResponse GenerateRefreshToken();

        TokenPairResponse GenerateTokenPair(TokenGenerationContext context);

        string HashRefreshToken(string refreshToken);

        bool VerifyRefreshTokenHash(string refreshToken, string refreshTokenHash);

        DateTimeOffset GetAccessTokenExpiresAtUtc();

        DateTimeOffset GetRefreshTokenExpiresAtUtc();

    }
}

//

//    /// <summary>
//    /// تولید Access Token و Refresh Token برای کاربر
//    /// </summary>
//    /// <param name="userId">شناسه کاربر</param>
//    /// <param name="tenantId">شناسه Tenant</param>
//    /// <param name="email">ایمیل کاربر</param>
//    /// <param name="userName">نام کاربری</param>
//    /// <param name="roles">لیست نقش‌های کاربر</param>
//    /// <param name="sessionId">شناسه یکتای Session</param>
//    /// <param name="cancellationToken">توکن لغو</param>
//    /// <returns>Access Token و Refresh Token</returns>
//    Task<TokenResult> GenerateTokensAsync(
//        UserId userId,
//        TenantId tenantId,
//        string email,
//        string? userName,
//        IEnumerable<string> roles,
//        Guid sessionId,
//        CancellationToken cancellationToken = default);

//    /// <summary>
//    /// اعتبارسنجی Refresh Token و تولید Access Token جدید
//    /// </summary>
//    /// <param name="refreshToken">Refresh Token</param>
//    /// <param name="cancellationToken">توکن لغو</param>
//    /// <returns>Access Token و Refresh Token جدید</returns>
//    Task<TokenResult> RefreshTokenAsync(
//        string refreshToken,
//        CancellationToken cancellationToken = default);

//    /// <summary>
//    /// ابطال Refresh Token (برای Logout)
//    /// </summary>
//    /// <param name="refreshToken">Refresh Token</param>
//    /// <param name="cancellationToken">توکن لغو</param>
//    Task RevokeTokenAsync(
//        string refreshToken,
//        CancellationToken cancellationToken = default);
//}

///// <summary>
///// نتیجه تولید Token
///// </summary>
//public sealed record TokenResult(
//    string AccessToken,
//    string RefreshToken,
//    DateTime AccessTokenExpiresAt,
//    DateTime RefreshTokenExpiresAt
//);



