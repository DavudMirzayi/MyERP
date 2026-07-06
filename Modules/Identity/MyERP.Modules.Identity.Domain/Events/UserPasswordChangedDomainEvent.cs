using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Events
{
    /// <summary>
    /// رویداد تغییر رمز عبور
    /// برای ارسال اعلان امنیتی به کاربر و لاگ استفاده می‌شود
    /// </summary>
    public sealed record UserPasswordChangedDomainEvent(
        UserId UserId,
        TenantId TenantId,
        DateTime ChangedAtUtc
    ) : DomainEvent;
}
