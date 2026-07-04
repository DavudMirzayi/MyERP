namespace MyERP.Modules.Identity.Application.Constants
{

    /// <summary>
    /// نام رخدادهای Audit مربوط به ماژول Identity.
    /// 
    /// استفاده از این کلاس باعث می‌شود EventTypeها در کل سیستم یکپارچه باشند.
    /// </summary>
    public static class IdentityAuditEvents
    {
        // User
        public const string UserRegistered = "UserRegistered";
        public const string UserCreated = "UserCreated";
        public const string UserUpdated = "UserUpdated";
        public const string UserDeleted = "UserDeleted";
        public const string UserActivated = "UserActivated";
        public const string UserDeactivated = "UserDeactivated";
        public const string UserSuspended = "UserSuspended";

        // Authentication
        public const string LoginSucceeded = "LoginSucceeded";
        public const string LoginFailed = "LoginFailed";
        public const string LogoutSucceeded = "LogoutSucceeded";
        public const string LogoutFailed = "LogoutFailed";

        // Password
        public const string PasswordChanged = "PasswordChanged";
        public const string PasswordResetRequested = "PasswordResetRequested";
        public const string PasswordResetSucceeded = "PasswordResetSucceeded";
        public const string PasswordResetFailed = "PasswordResetFailed";

        // Token
        public const string AccessTokenGenerated = "AccessTokenGenerated";
        public const string RefreshTokenIssued = "RefreshTokenIssued";
        public const string RefreshTokenRotated = "RefreshTokenRotated";
        public const string RefreshTokenRevoked = "RefreshTokenRevoked";
        public const string RefreshTokenReuseDetected = "RefreshTokenReuseDetected";

        // Lockout
        public const string AccountLocked = "AccountLocked";
        public const string AccountUnlocked = "AccountUnlocked";

        // MFA
        public const string MfaRequired = "MfaRequired";
        public const string MfaSucceeded = "MfaSucceeded";
        public const string MfaFailed = "MfaFailed";
        public const string MfaEnabled = "MfaEnabled";
        public const string MfaDisabled = "MfaDisabled";

        // Email / Phone Confirmation
        public const string EmailConfirmationRequested = "EmailConfirmationRequested";
        public const string EmailConfirmed = "EmailConfirmed";
        public const string PhoneConfirmationRequested = "PhoneConfirmationRequested";
        public const string PhoneConfirmed = "PhoneConfirmed";

        // Role
        public const string RoleAssigned = "RoleAssigned";
        public const string RoleRemoved = "RoleRemoved";
    }


}
