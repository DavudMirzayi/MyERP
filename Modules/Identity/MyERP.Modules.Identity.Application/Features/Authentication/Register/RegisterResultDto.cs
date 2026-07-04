namespace MyERP.Modules.Identity.Application.Features.Authentication.Register
{

    public sealed record RegisterResultDto(Guid UserId, string Email, bool EmailConfirmationRequired);
}

/// <summary>
/// خروجی Use Case ثبت‌نام کاربر.
/// این Response اطلاعات حساس مثل Password یا Token فعال‌سازی را برنمی‌گرداند.
/// </summary>
/// <param name="UserId">
/// شناسه کاربر ثبت‌شده.
/// این مقدار برای پیگیری عملیات در کلاینت یا لاگ‌ها قابل استفاده است.
/// </param>
/// <param name="Email">
/// ایمیل کاربر ثبت‌شده.
/// معمولاً برای نمایش پیام‌هایی مثل "ایمیل فعال‌سازی ارسال شد" استفاده می‌شود.
/// </param>
/// <param name="EmailConfirmationRequired">
/// مشخص می‌کند آیا کاربر برای فعال‌سازی حساب باید ایمیل خود را تایید کند یا نه.
/// در سیاست فعلی سیستم مقدار این فیلد true است.
/// </param>
