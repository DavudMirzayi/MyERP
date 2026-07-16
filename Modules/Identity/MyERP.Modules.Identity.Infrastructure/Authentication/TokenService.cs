
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MyERP.Modules.Identity.Application.Abstractions.Tokens;
using MyERP.Modules.Identity.Application.Features.Authentication.Options;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Application.Models.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MyERP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class TokenService : ITokenService
    {
        private readonly JwtOptions _jwtOptions;
        private readonly RefreshTokenOptions _refreshTokenOptions;
        private readonly IdentitySecurityOptions _securityOptions;

        public TokenService(IOptions<JwtOptions> jwtOptions, IOptions<RefreshTokenOptions> refreshOptions, IdentitySecurityOptions securityOptions)
        {
            _jwtOptions = jwtOptions.Value;
            _refreshTokenOptions = refreshOptions.Value;
            _securityOptions = securityOptions;
        }

        public AccessTokenResponse GenerateAccessToken(TokenGenerationContext context)
        {


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(_jwtOptions.AccessTokenLifetimeMinutes);

            var jwtId = Guid.NewGuid().ToString();

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, context.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, context.Email),
            new(JwtRegisteredClaimNames.Jti, jwtId)
        };


            //if (context.TenantId != null)
            //    claims.Add(new Claim("tenant_id", context.TenantId.Value.ToString()));

            if (context.TenantId != null)
                claims.Add(new Claim(IdentityClaimTypes.TenantId, context.TenantId.Value.ToString()));

            if (context.UserName != null)
                claims.Add(new Claim("username", context.UserName));

            if (context.SecurityStamp != null)
                claims.Add(new Claim(IdentityClaimTypes.SecurityStamp, context.SecurityStamp));

            //if (context.SessionId != null)
            //    claims.Add(new Claim("session_id", context.SessionId));
            if (context.SessionId != null)
                claims.Add(new Claim(IdentityClaimTypes.SessionId, context.SessionId));

            //if (context.DeviceId != null)
            //    claims.Add(new Claim("device_id", context.DeviceId));
            if (context.DeviceId != null)
                claims.Add(new Claim(IdentityClaimTypes.DeviceId, context.DeviceId));

            foreach (var role in context.Roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            foreach (var permission in context.Permissions)
                claims.Add(new Claim(IdentityClaimTypes.Permission, permission));

            var token = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: credentials);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new AccessTokenResponse(
                tokenString,
                "Bearer",
                expires,
                jwtId);
        }

        public RefreshTokenResponse GenerateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(_refreshTokenOptions.SizeBytes);

            var refreshToken = Convert.ToBase64String(bytes);

            var expires = DateTime.UtcNow.AddDays(_refreshTokenOptions.LifetimeDays);

            return new RefreshTokenResponse(refreshToken, expires);
        }

        public TokenPairResponse GenerateTokenPair(TokenGenerationContext context)
        {
            var accessToken = GenerateAccessToken(context);

            var refreshToken = GenerateRefreshToken();

            return new TokenPairResponse(accessToken, refreshToken);
        }

        public string HashRefreshToken(string refreshToken)
        {
            using var hmac = new HMACSHA256(
                Encoding.UTF8.GetBytes(_refreshTokenOptions.TokenHashPepper));

            var hash = hmac.ComputeHash(
                Encoding.UTF8.GetBytes(refreshToken));

            return Convert.ToBase64String(hash);
        }

        public bool VerifyRefreshTokenHash(string refreshToken, string refreshTokenHash)
        {
            var computedHash = HashRefreshToken(refreshToken);

            return CryptographicOperations.FixedTimeEquals(
                Convert.FromBase64String(computedHash),
                Convert.FromBase64String(refreshTokenHash));
        }

        public DateTimeOffset GetAccessTokenExpiresAtUtc()
    => DateTimeOffset.UtcNow.AddMinutes(_securityOptions.AccessTokenExpirationMinutes);

        public DateTimeOffset GetRefreshTokenExpiresAtUtc()
            => DateTimeOffset.UtcNow.AddDays(_securityOptions.RefreshTokenExpirationDays);
    }
}

//appsettings.json
//"Identity": {
//  "Jwt": {
//    "Issuer": "MyERP",
//    "Audience": "MyERP.Client",
//    "SigningKey": "SUPER_SECRET_KEY_CHANGE_THIS",
//    "AccessTokenLifetimeMinutes": 15,
//    "IncludeRoles": true,
//    "ClockSkewSeconds": 30
//  },
//  "RefreshTokens": {
//    "LifetimeDays": 30,
//    "SizeBytes": 64,
//    "TokenHashPepper": "VERY_SECRET_PEPPER"
//  }
//}
