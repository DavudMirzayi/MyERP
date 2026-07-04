using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using System.Windows.Input;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
{
    public sealed record LoginCommand(string Identifier, string Password, string? DeviceId, string? IpAddress, string? UserAgent) : IRequest<Result<LoginResultDto>>;

  //  public sealed record LoginCommand(string Identifier, string Password, string? DeviceId, string? IpAddress, string? UserAgent) : ICommand<Result<LoginResultDto>>;

}

/// <summary>
/// Command مربوط به ورود کاربر به سیستم.
/// کاربر می‌تواند با ایمیل، شماره موبایل یا نام کاربری وارد شود.
/// </summary>
/// <param name="Identifier">
/// شناسه ورود کاربر.
/// این مقدار می‌تواند ایمیل، شماره موبایل یا نام کاربری باشد.
/// نوع آن توسط LoginIdentifierDetector تشخیص داده می‌شود.
/// </param>
/// <param name="Password">
/// رمز عبور خام واردشده توسط کاربر.
/// این مقدار فقط برای بررسی با Password Hash استفاده می‌شود و نباید ذخیره یا لاگ شود.
/// </param>
/// <param name="DeviceId">
/// شناسه دستگاه کاربر.
/// این مقدار اختیاری است و برای مدیریت نشست‌ها، Refresh Tokenها و Audit قابل استفاده است.
/// </param>
/// <param name="IpAddress">
/// آدرس IP کلاینت.
/// این مقدار برای Audit Log و تحلیل‌های امنیتی استفاده می‌شود.
/// بهتر است از HttpContext یا Request Context پر شود، نه مستقیماً از Body کاربر.
/// </param>
/// <param name="UserAgent">
/// اطلاعات User-Agent کلاینت.
/// این مقدار برای Audit Log، مدیریت نشست‌ها و تشخیص دستگاه استفاده می‌شود.
/// </param>