namespace MyERP.Modules.Identity.Domain.Enums
{

    /// <summary>
    /// انواع روش‌های احراز هویت پشتیبانی‌شده.
    /// </summary>
    public enum AuthenticationMethodType
    {
        Password = 0,
        OAuth2 = 1,
        OTP = 2,
        MagicLink = 3
    }

}
