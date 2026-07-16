namespace MyERP.Modules.Identity.Domain.Enums
{
    public enum UserTokenType
    {
        RefreshToken = 1,
        EmailConfirmation = 2,
        PasswordReset = 3,
        MfaSecret = 4
    }
}
