using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Events
{
    /// <summary>
    /// رویداد ورود موفق کاربر
    /// برای لاگ امنیتی، شناسایی ورود مشکوک، و آمار استفاده می‌شود
    /// </summary>
    public sealed record UserLoggedInDomainEvent(
        UserId UserId,
        TenantId TenantId,
        AuthenticationMethodType Method,
        string IpAddress,
        string? UserAgent,
        DateTime LoggedInAtUtc
    ) : DomainEvent;
}
