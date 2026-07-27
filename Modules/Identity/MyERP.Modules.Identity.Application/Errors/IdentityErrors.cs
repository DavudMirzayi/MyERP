using MyERP.BuildingBlocks.Application.Errors;
using MyERP.Modules.Identity.Domain.ValueObjects;
using static MyERP.Modules.Identity.Domain.Errors.IdentityDomainErrors;
using static System.Runtime.InteropServices.JavaScript.JSType;
/// <summary>
/// کاتالوگ مرکزی تمام خطاهای مربوط به ماژول Identity
/// 
/// هدف این کلاس:
/// - جلوگیری از پراکندگی ErrorCode ها در کل سیستم
/// - ثابت نگه داشتن کدهای خطا برای کلاینت‌ها
/// - ساده کردن Localization
/// - ساده کردن Logging و Monitoring
/// 
/// تمام Handler ها، Validator ها و سرویس‌های Application
/// باید فقط از خطاهای تعریف شده در این کلاس استفاده کنند.
/// </summary>
/// 
namespace MyERP.Modules.Identity.Application.Errors
{
    public static class IdentityErrors
    {

        #region User Errors

        // خطاهای مرتبط با موجودیت User
        // مانند پیدا نشدن کاربر، تکراری بودن ایمیل و غیره

        public static class User
        {
            public static AppError NotFound(Guid userId) =>
                AppError.NotFound(code: "Identity.User.NotFound", defaultMessage: "User was not found.", parameters: ErrorParameters.Create(("UserId", userId)));

            public static AppError Unauthenticated(string userName) =>
                AppError.Unauthorized(code: "Identity.User.Unauthenticated", defaultMessage: "User is not authenticated." ,parameters: ErrorParameters.Create(("UserName", userName)));


            public static AppError NotFoundByEmail(string email) =>
                AppError.NotFound(code: "Identity.User.NotFoundByEmail", defaultMessage: "User was not found.", parameters: ErrorParameters.Create(("Email", email)));

            public static AppError NotFoundByMobileNumber(string mobileNumber) =>
                AppError.NotFound(code: "Identity.User.NotFoundByMobileNumber", defaultMessage: "User was not found.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));

            public static AppError NotFoundByUserName(string userName) =>
                 AppError.NotFound(code: "Identity.User.NotFoundByUserName", defaultMessage: "User was not found.", parameters: ErrorParameters.Create(("UserName", userName)));

            public static AppError NotFoundByNationalCode(string nationalCode) =>
                AppError.NotFound(code: "Identity.User.NotFoundByNationalCode", defaultMessage: "User was not found.", parameters: ErrorParameters.Create(("NationalCode", nationalCode)));


            public static AppError EmailAlreadyExists(string email) =>
                AppError.Conflict(code: "Identity.User.EmailAlreadyExists", defaultMessage: "Email address is already used.", parameters: ErrorParameters.Create(("Email", email)));

            public static AppError MobileNumberAlreadyExists(string mobileNumber) =>
                AppError.Conflict(code: "Identity.User.MobilrNumberAlreadyExists", defaultMessage: "Mobile number is already used.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));

            public static AppError UserNameAlreadyExists(string userName) =>
                AppError.Conflict(code: "Identity.User.UserNameAlreadyExists", defaultMessage: "Username is already used.", parameters: ErrorParameters.Create(("UserName", userName)));

            public static AppError NationalCodeAlreadyExists(string nationalCode) =>
                 AppError.Conflict(code: "Identity.User.NationalCodeAlreadyExists", defaultMessage: "National code is already used.", parameters: ErrorParameters.Create(("NationalCode", nationalCode)));

            public static AppError Suspended(Guid userId) =>
                AppError.Forbidden(code: "Identity.User.Suspended", defaultMessage: "The user account is suspended.", parameters: ErrorParameters.Create(("UserId", userId)));

            public static AppError Inactive(Guid userId) =>
                AppError.Forbidden(code: "Identity.User.Inactive", defaultMessage: "The user account is inactive.", parameters: ErrorParameters.Create(("UserId", userId)));
        }

        #endregion


        #region Registration Errors
        // خطاهای مرتبط با فرآیند ثبت نام

        public static class Registration
        {
            public static AppError Disabled() =>
                AppError.Forbidden(code: "Identity.Registration.Disabled", defaultMessage: "User registration is disabled.");

            public static AppError InvitationInvalid() =>
                AppError.Validation(code: "Identity.Registration.InvitationInvalid", defaultMessage: "The invitation is invalid.");

            public static AppError InvitationExpired(DateTime? expiredAtUtc = null) =>
                AppError.Validation(code: "Identity.Registration.InvitationExpired", defaultMessage: "The invitation has expired.", parameters: ErrorParameters.Create(("ExpiredAtUtc", expiredAtUtc)));

            public static AppError PasswordMismatch() =>
                AppError.Validation(code: "Identity.Registration.PasswordMismatch", defaultMessage: "Password and confirmation password do not match.");

            public static AppError InvalidEmail(string? email = null) =>
                AppError.Validation(code: "Identity.Registration.InvalidEmail", defaultMessage: "Email address format is invalid.", parameters: ErrorParameters.Create(("Email", email)));


            public static AppError InvalidMobileNumber(string? mobileNumber = null) =>
                AppError.Validation(code: "Identity.Registration.InvalidMobileNumber", defaultMessage: "Mobile number format is invalid.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));

            public static AppError EmptyMobileNumber(string? mobileNumber = null) =>
                AppError.Validation(code: "Identity.Registration.EmptymobileNumber", defaultMessage: "Mobile number can not be empty.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));

            public static AppError MobileNumberAlreadyExists(string? mobileNumber = null) =>
                AppError.Conflict(code: "Identity.Registration.MobileNumberAlreadyExists", defaultMessage: "Mobile number already exists.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));


            public static AppError EmptyNationalCode(string? mobileNumber = null) =>
                AppError.Validation(code: "Identity.Registration.EmptyNationalCode", defaultMessage: " National Code can not be empty.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));

            public static AppError InvalidNationalCode(string? nationalCode = null) =>
                AppError.Validation(code: "Identity.Registration.InvalidNationalCode", defaultMessage: "National code format is invalid.", parameters: ErrorParameters.Create(("NationalCode", nationalCode)));

            public static AppError NationalCodeAlreadyExists(string? mobileNumber = null) =>
                AppError.Conflict(code: "Identity.Registration.NationalCodeAlreadyExists", defaultMessage: "National code already exists.", parameters: ErrorParameters.Create(("MobileNumber", mobileNumber)));



        }


        #endregion


        #region Authentication Errors
        // خطاهای مرتبط با Login / Logout / Credential Validation

        public static class Authentication
        {
            public static AppError InvalidCredentials() =>
                AppError.Unauthorized(code: "Identity.Authentication.InvalidCredentials", defaultMessage: "Invalid username or password.");

            public static AppError UserSuspended(Guid? userId = null) =>
                AppError.Forbidden(code: "Identity.Authentication.UserSuspended", defaultMessage: "The user account is suspended.", parameters: ErrorParameters.Create(("UserId", userId)));

            public static AppError UserInactive(Guid? userId = null) =>
                AppError.Forbidden(code: "Identity.Authentication.UserInactive", defaultMessage: "The user account is inactive.", parameters: ErrorParameters.Create(("UserId", userId)));

            public static AppError EmailNotConfirmed(string? email = null) =>
                AppError.Forbidden(code: "Identity.Authentication.EmailNotConfirmed", defaultMessage: "Email address is not confirmed.", parameters: ErrorParameters.Create(("Email", email)));

            public static AppError PhoneNotConfirmed(string? mobileNumber = null) =>
                AppError.Forbidden(code: "Identity.Authentication.PhoneNotConfirmed", defaultMessage: "Phone number is not confirmed.", parameters: ErrorParameters.Create(("mobileNumber", mobileNumber)));

            public static AppError InvalidToken(string? purpose = null) =>
                AppError.Unauthorized(code: "Identity.Authentication.InvalidToken", defaultMessage: "The provided token is invalid.", parameters: ErrorParameters.Create(("Purpose", purpose)));

            public static AppError TokenExpired(string? purpose = null, DateTime? expiredAtUtc = null) =>
                AppError.Unauthorized(code: "Identity.Authentication.TokenExpired", defaultMessage: "The provided token has expired.", parameters: ErrorParameters.Create(("Purpose", purpose), ("ExpiredAtUtc", expiredAtUtc)));

            public static AppError AccountLocked(Guid? userId = null, DateTime? lockedUntilUtc = null) =>
               AppError.Forbidden(code: "Identity.Authentication.AccountLocked", defaultMessage: "The user account is temporarily locked.", parameters: ErrorParameters.Create(("UserId", userId), ("LockedUntilUtc", lockedUntilUtc)));

            public static AppError TooManyRequests(int? retryAfterSeconds = null) =>
                AppError.Create(code: "Identity.Authentication.TooManyRequests", type: ErrorType.TooManyRequests, defaultMessage: "Too many failed login attempts. Please try again later.", parameters: ErrorParameters.Create(("RetryAfterSeconds", retryAfterSeconds)));

            public static AppError MfaRequired(Guid userId) =>
             AppError.Unauthorized(code: "Identity.Authentication.MfaRequired", defaultMessage: "Multi factor authentication is required.", parameters: ErrorParameters.Create(("UserId", userId)));

            public static AppError SessionExpired(string? sessionId = null) =>
                AppError.Unauthorized(code: "Identity.Authentication.SessionExpired", defaultMessage: "Authentication session has expired.", parameters: ErrorParameters.Create(("SessionId", sessionId)));

            public static AppError SessionRevoked(string? sessionId = null) =>
                AppError.Unauthorized(code: "Identity.Authentication.SessionRevoked", defaultMessage: "Authentication session has been revoked.", parameters: ErrorParameters.Create(("SessionId", sessionId)));

            public static AppError InvalidLoginIdentifier() =>
                AppError.Unauthorized(code: "Identity.Authentication.InvalidLoginIdentifier", defaultMessage: "Login identifier is invalid.", parameters: null);

        }

        #endregion


        #region Role Errors

        public static class Role
        {
            public static AppError NotFound(Guid roleId) =>
                AppError.NotFound(code: "Identity.Role.NotFound", defaultMessage: "Role was not found.", parameters: ErrorParameters.Create(("RoleId", roleId)));

            public static AppError NotFoundByName(string roleName) =>
                AppError.NotFound(code: "Identity.Role.NotFoundByName", defaultMessage: "Role was not found.", parameters: ErrorParameters.Create(("RoleName", roleName)));

            public static AppError AlreadyAssigned(Guid userId, Guid roleId) =>
                AppError.Conflict(code: "Identity.Role.AlreadyAssigned", defaultMessage: "The role is already assigned to the user.", parameters: ErrorParameters.Create(("UserId", userId), ("RoleId", roleId)));

            public static AppError NameAlreadyExists(string roleName) =>
                AppError.Conflict(code: "Identity.Role.NameAlreadyExists", defaultMessage: "Role name is already used.", parameters: ErrorParameters.Create(("RoleName", roleName)));

            public static AppError CannotRemoveLastAdmin(Guid userId, Guid roleId) =>
                AppError.BusinessRule(code: "Identity.Role.CannotRemoveLastAdmin", defaultMessage: "The last administrator role cannot be removed.", parameters: ErrorParameters.Create(("UserId", userId), ("RoleId", roleId)));

            public static AppError DefaultRoleNotConfigured(Guid roleId) =>
                AppError.Failure(code: "Identity.Role.DefaultRoleNotConfigured", defaultMessage: "Default role is not configured.", parameters: ErrorParameters.Create(("RoleId", roleId)));

        }

        #endregion


        #region Token Errors

        public static class Token
        {
            public static AppError Invalid(string? tokenType = null) =>
                AppError.Unauthorized(code: "Identity.Token.Invalid", defaultMessage: "Token is invalid.", parameters: ErrorParameters.Create(("TokenType", tokenType)));

            public static AppError Expired(string? tokenType = null, DateTime? expiredAtUtc = null) =>
                AppError.Unauthorized(code: "Identity.Token.Expired", defaultMessage: "Token has expired.", parameters: ErrorParameters.Create(("TokenType", tokenType), ("ExpiredAtUtc", expiredAtUtc)));

            public static AppError Revoked(string? tokenType = null) =>
                AppError.Unauthorized(code: "Identity.Token.Revoked", defaultMessage: "Token has been revoked.", parameters: ErrorParameters.Create(("TokenType", tokenType)));

            public static AppError NotFound(string? tokenType = null) =>
                AppError.NotFound(code: "Identity.Token.NotFound", defaultMessage: "Token was not found.", parameters: ErrorParameters.Create(("TokenType", tokenType)));

            /// <summary>
            /// اگر RefreshToken دوباره استفاده شود (Token Reuse Attack)
            /// </summary>
            public static AppError ReuseDetected() =>
                AppError.Forbidden(code: "Identity.Token.ReuseDetected", defaultMessage: "Refresh token reuse detected.");

            public static AppError UnsupportedType(string? tokenType = null) =>
                AppError.Validation(code: "Identity.Token.UnsupportedType", defaultMessage: "Token type is not supported.", parameters: ErrorParameters.Create(("TokenType", tokenType)));

        }

        #endregion


        #region Password Errors

        public static class Password
        {
            public static AppError TooWeak() =>
                AppError.Validation(code: "Identity.Password.TooWeak", defaultMessage: "Password does not meet security requirements.");
            public static AppError InvalidCurrentPassword() =>
                AppError.Validation(code: "Identity.Password.InvalidCurrentPassword", defaultMessage: "Current password is invalid.");

            public static AppError ResetTokenInvalid() =>
                AppError.Unauthorized(code: "Identity.Password.ResetTokenInvalid", defaultMessage: "Password reset token is invalid.");

            public static AppError ResetTokenExpired(DateTime? expiredAtUtc = null) =>
                AppError.Unauthorized(code: "Identity.Password.ResetTokenExpired", defaultMessage: "Password reset token has expired.", parameters: ErrorParameters.Create(("ExpiredAtUtc", expiredAtUtc)));


            public static AppError ReusedPassword() =>
                AppError.BusinessRule(code: "Identity.Password.ReusedPassword", defaultMessage: "New password must be different from the current password.");

            public static AppError ChangeNotAllowed() =>
                AppError.Forbidden(code: "Identity.Password.ChangeNotAllowed", defaultMessage: "Password change is not allowed for this account.");
        }

        #endregion


        #region Tenant Errors

        public static class Tenant
        {
            public static AppError InvalidId(string? value = null) =>
                AppError.Validation(code: "Identity.Tenant.InvalidId", defaultMessage: "Tenant id is invalid.", parameters: ErrorParameters.Create(("TenantId", value)));

            public static AppError NotResolved() =>
                AppError.Failure(code: "Identity.Tenant.NotResolved", defaultMessage: "Tenant could not be resolved from request.");

            public static AppError NotFound(Guid tenantId) =>
                AppError.NotFound(code: "Identity.Tenant.NotFound", defaultMessage: "Tenant was not found.", parameters: ErrorParameters.Create(("TenantId", tenantId)));

            public static AppError Inactive(Guid tenantId) =>
                AppError.Forbidden(code: "Identity.Tenant.Inactive", defaultMessage: "Tenant is inactive.", parameters: ErrorParameters.Create(("TenantId", tenantId)));
        }


        #endregion

    }

}
