using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Register
{
    public sealed record RegisterCommand(
        string TenantId,
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string? NationalCode,
        string? UserName,
        string Password,
        string ConfirmPassword)
        : IRequest<Result<RegisterResultDto>>;

    //    public sealed record RegisterCommand(
    //    Guid TenantId,
    //    string UserName,
    //    string FirstName,
    //    string LastName,
    //    string Email,
    //    string Password,
    //    string? PhoneNumber
    //) : ICommand<Result<RegisterResultDto>>;

}


/// <summary>
/// Command مربوط به ثبت‌نام کاربر جدید.
/// TenantId عمداً در این Command وجود ندارد چون باید از Context و ITenantProvider خوانده شود.
/// </summary>
/// <param name="FirstName">
/// نام کاربر.
/// این مقدار برای ساخت Value Object مربوط به FullName استفاده می‌شود.
/// </param>
/// <param name="LastName">
/// نام خانوادگی کاربر.
/// این مقدار برای ساخت Value Object مربوط به FullName استفاده می‌شود.
/// </param>
/// <param name="Email">
/// ایمیل کاربر.
/// ایمیل برای فعال‌سازی حساب و همچنین ورود به سیستم استفاده می‌شود.
/// </param>
/// <param name="PhoneNumber">
/// شماره موبایل کاربر.
/// این مقدار اختیاری است ولی اگر وارد شود باید در سطح Tenant یکتا باشد.
/// </param>
/// <param name="UserName">
/// نام کاربری کاربر.
/// این مقدار اختیاری است ولی اگر وارد شود باید در سطح Tenant یکتا باشد.
/// اگر وارد نشود، سیستم می‌تواند در Handler یا Domain بر اساس ایمیل مقدار مناسبی تولید کند.
/// </param>
/// <param name="Password">
/// رمز عبور خام واردشده توسط کاربر.
/// این مقدار فقط برای Hash شدن استفاده می‌شود و هرگز نباید ذخیره یا لاگ شود.
/// </param>
/// <param name="ConfirmPassword">
/// تکرار رمز عبور.
/// این مقدار برای Validation استفاده می‌شود و نباید ذخیره شود.
/// </param>
