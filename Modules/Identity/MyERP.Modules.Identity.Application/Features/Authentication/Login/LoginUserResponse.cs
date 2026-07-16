namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
{
    public sealed record LoginUserResponse(
    Guid UserId,
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAtUtc,
    DateTimeOffset RefreshTokenExpiresAtUtc,
    string SessionId,
    bool RequiresMfa = false);

}
//public sealed record LoginUserResponse(
//    Guid UserId,
//    string AccessToken,
//    string RefreshToken,
//    DateTime AccessTokenExpiresAtUtc,
//    DateTime RefreshTokenExpiresAtUtc,
//    string Status,
//    IReadOnlyCollection<string> Roles);

/// <summary>
/// خروجی Use Case ورود کاربر.
/// شامل توکن‌های احراز هویت و اطلاعات وضعیت Login است.
/// </summary>
/// <param name="UserId">
/// شناسه کاربری که با موفقیت وارد سیستم شده است.
/// </param>
/// <param name="AccessToken">
/// Access Token صادرشده برای کاربر.
/// این توکن معمولاً JWT کوتاه‌عمر است.
/// </param>
/// <param name="RefreshToken">
/// Refresh Token خام صادرشده برای کاربر.
/// این مقدار فقط همین یک بار به کلاینت برگردانده می‌شود و در دیتابیس فقط Hash آن ذخیره خواهد شد.
/// </param>
/// <param name="AccessTokenExpiresAtUtc">
/// زمان انقضای Access Token بر اساس UTC.
/// </param>
/// <param name="RefreshTokenExpiresAtUtc">
/// زمان انقضای Refresh Token بر اساس UTC.
/// </param>
/// <param name="RequiresMfa">
/// مشخص می‌کند آیا Login نیاز به مرحله MFA دارد یا نه.
/// در فاز فعلی MFA enforce نمی‌شود، اما این فیلد برای توسعه آینده آماده است.
/// </param>