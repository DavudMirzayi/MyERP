using Microsoft.AspNetCore.Http;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.ValueObjects;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MyERP.Modules.Identity.Infrastructure.Authentication
{
    public sealed class HttpContextCurrentUser : ICurrentUser
    {
        private static readonly string[] UserIdClaimTypes =
        [
            JwtRegisteredClaimNames.Sub,
        ClaimTypes.NameIdentifier
        ];

        private static readonly string[] EmailClaimTypes =
        [
            IdentityClaimTypes.Email,
        JwtRegisteredClaimNames.Email,
        ClaimTypes.Email
        ];

        private static readonly string[] UserNameClaimTypes =
        [
            IdentityClaimTypes.UserName,
        ClaimTypes.Name,
        JwtRegisteredClaimNames.UniqueName
        ];

        private static readonly string[] JwtIdClaimTypes =
        [
            IdentityClaimTypes.JwtId,
        JwtRegisteredClaimNames.Jti
        ];

        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpContextCurrentUser(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

        public UserId? UserId
        {
            get
            {
                var rawValue = FindFirstValue(UserIdClaimTypes);

                return Guid.TryParse(rawValue, out var userId)
                    ? UserId.Create(userId)
                    : null;
            }
        }

        public string? Email => FindFirstValue(EmailClaimTypes);

        public string? UserName => FindFirstValue(UserNameClaimTypes);

        public TenantId? TenantId
        {
            get
            {
                var rawValue = FindFirstValue(IdentityClaimTypes.TenantId);

                return Guid.TryParse(rawValue, out var tenantId)
                    ? TenantId.Create(tenantId)
                    : null;
            }
        }

        public string? SessionId => FindFirstValue(IdentityClaimTypes.SessionId);

        public string? JwtId => FindFirstValue(JwtIdClaimTypes);

        public string? DeviceId => FindFirstValue(IdentityClaimTypes.DeviceId);

        public string? SecurityStamp => FindFirstValue(IdentityClaimTypes.SecurityStamp);

        public IReadOnlyCollection<string> Roles =>
            GetDistinctClaimValues(ClaimTypes.Role);

        public IReadOnlyCollection<string> Permissions =>
            GetDistinctClaimValues(IdentityClaimTypes.Permission);

        Guid? ICurrentUser.UserId => UserId;

        Guid? ICurrentUser.TenantId => TenantId;

        public bool IsInRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
            {
                return false;
            }

            return Roles.Contains(role, StringComparer.OrdinalIgnoreCase);
        }

        public bool HasPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(permission))
            {
                return false;
            }

            return Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
        }

        public string? GetClaimValue(string claimType)
        {
            if (string.IsNullOrWhiteSpace(claimType))
            {
                return null;
            }

            return Principal?.FindFirst(claimType)?.Value;
        }

        public IReadOnlyCollection<string> GetClaimValues(string claimType)
        {
            if (string.IsNullOrWhiteSpace(claimType) || Principal is null)
            {
                return Array.Empty<string>();
            }

            return Principal.Claims
                .Where(x => string.Equals(x.Type, claimType, StringComparison.Ordinal))
                .Select(x => x.Value)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }

        private string? FindFirstValue(string claimType)
        {
            if (string.IsNullOrWhiteSpace(claimType))
            {
                return null;
            }

            return Principal?.FindFirst(claimType)?.Value;
        }

        private string? FindFirstValue(IEnumerable<string> claimTypes)
        {
            if (Principal is null)
            {
                return null;
            }

            foreach (var claimType in claimTypes)
            {
                var value = Principal.FindFirst(claimType)?.Value;
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value;
                }
            }

            return null;
        }

        private IReadOnlyCollection<string> GetDistinctClaimValues(string claimType)
        {
            if (string.IsNullOrWhiteSpace(claimType) || Principal is null)
            {
                return Array.Empty<string>();
            }

            return Principal.Claims
                .Where(x => string.Equals(x.Type, claimType, StringComparison.Ordinal))
                .Select(x => x.Value)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
        }
    }
}

//این کلاس claims را می‌خواند.
//sub
//email
//tenant_id
//session_id
//device_id
//role
//permission
//jti
