using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

/// <summary>
/// رویداد ثبت‌نام موفق کاربر
/// این رویداد بعد از SaveChanges منتشر می‌شود و می‌تواند برای:
/// - ارسال ایمیل خوش‌آمدگویی
/// - ارسال SMS تأیید
/// - لاگ امنیتی
/// - ایجاد پروفایل اولیه در ماژول‌های دیگر (CRM, HR)
/// استفاده شود
/// </summary>
namespace MyERP.Modules.Identity.Domain.Events
{
    public sealed record UserRegisteredDomainEvent(
        UserId UserId,
        TenantId TenantId,
        Email Email,
        string? UserName,
        DateTime RegisteredAtUtc) : DomainEvent
    {
    }
}
