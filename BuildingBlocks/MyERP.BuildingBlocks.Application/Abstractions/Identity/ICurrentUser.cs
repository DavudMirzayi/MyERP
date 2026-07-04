using MyERP.Modules.Identity.Domain.ValueObjects;
using System.Security.Claims;

namespace MyERP.BuildingBlocks.Application.Abstractions.Identity
{

    public interface ICurrentUser
    {
        /// <summary>
        /// Principal جاری HTTP request.
        /// اگر request بدون احراز هویت باشد ممکن است null باشد.
        /// </summary>
        ClaimsPrincipal? Principal { get; }

        /// <summary>
        /// آیا کاربر احراز هویت شده است؟
        /// </summary>
        bool IsAuthenticated { get; }

        /// <summary>
        /// شناسه‌ی کاربر جاری. اگر احراز هویت نشده باشد null است.
        /// </summary>
        UserId? UserId { get; }

        /// <summary>
        /// ایمیل کاربر جاری.
        /// </summary>
        string? Email { get; }

        /// <summary>
        /// نام کاربری کاربر جاری.
        /// </summary>
        string? UserName { get; }

        /// <summary>
        /// شناسه Tenant جاری در سیستم Multi-Tenant.
        /// </summary>
        TenantId? TenantId { get; }

        /// <summary>
        /// شناسه نشست جاری.
        /// </summary>
        string? SessionId { get; }

        /// <summary>
        /// شناسه یکتای JWT (jti).
        /// </summary>
        string? JwtId { get; }

        /// <summary>
        /// شناسه دستگاه جاری.
        /// </summary>
        string? DeviceId { get; }

        /// <summary>
        /// Security stamp کاربر.
        /// </summary>
        string? SecurityStamp { get; }

        /// <summary>
        /// لیست Roleهای کاربر جاری.
        /// </summary>
        IReadOnlyCollection<string> Roles { get; }

        /// <summary>
        /// لیست Permissionهای کاربر جاری.
        /// </summary>
        IReadOnlyCollection<string> Permissions { get; }

        /// <summary>
        /// بررسی داشتن یک Role خاص.
        /// </summary>
        bool IsInRole(string role);

        /// <summary>
        /// بررسی داشتن یک Permission خاص.
        /// </summary>
        bool HasPermission(string permission);

        /// <summary>
        /// خواندن claim اول با type مشخص.
        /// </summary>
        string? GetClaimValue(string claimType);

        /// <summary>
        /// خواندن همه claimهای یک type مشخص.
        /// </summary>
        IReadOnlyCollection<string> GetClaimValues(string claimType);
    }

}
