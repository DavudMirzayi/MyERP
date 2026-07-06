using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Events
{
    /// <summary>
    /// رویداد ثبت‌نام موفق کاربر
    /// این رویداد بعد از SaveChanges منتشر می‌شود و می‌تواند برای:
    /// - ارسال ایمیل خوش‌آمدگویی
    /// - ارسال SMS تأیید
    /// - لاگ امنیتی
    /// - ایجاد پروفایل اولیه در ماژول‌های دیگر (CRM, HR)
    /// استفاده شود
    /// </summary>
    public sealed record UserRegisteredDomainEvent(
        UserId UserId,
        Email Email,
        string? UserName,
        TenantId TenantId,
        DateTime RegisteredAtUtc) : DomainEvent
    {
    }
}
