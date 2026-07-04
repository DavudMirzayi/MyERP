namespace MyERP.Modules.Identity.Application.Features.Authentication.Tokens
{
    public static class IdentityRevocationReasons
    {
        public const string Logout = "Logout";
        public const string LogoutAll = "LogoutAll";
        public const string PasswordChanged = "PasswordChanged";
        public const string SecurityEvent = "SecurityEvent";
        public const string RefreshTokenRotated = "RefreshTokenRotated";
        public const string RefreshTokenReuseDetected = "RefreshTokenReuseDetected";

    }
}
