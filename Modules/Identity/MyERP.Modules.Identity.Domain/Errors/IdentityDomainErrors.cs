using MyERP.BuildingBlocks.Application.Errors;
/// <summary>
/// خطاهای سطح Domain برای ماژول Identity.
/// این کلاس فقط شامل خطاهای است که توسط Value Object ها
/// و Aggregate های Domain تولید می‌شوند:
///   - خطاهای فرمت و ساختار (مثل ایمیل نادرست)
///   - خطاهای invariant های Domain (مثل وضعیت نامعتبر)
/// 
/// خطاهای business-level مثل "ایمیل تکراری" یا "ثبت‌نام غیرفعال"
/// در IdentityErrors (لایه Application) تعریف می‌شوند.
/// قانون وابستگی:
///   Domain فقط به BuildingBlocks.Application.Errors وابسته است
///   و هرگز به لایه Application ماژول وابسته نمی‌شود.
/// </summary>
/// 
namespace MyERP.Modules.Identity.Domain.Errors
{
    public static class IdentityDomainErrors
    {
        #region Email

        public static class Email
        {
            /// <summary>ایمیل خالی یا null ارسال شده</summary>
            public static AppError Empty =>
                AppError.Validation(code: "Identity.Email.Empty", defaultMessage: "Email address cannot be empty.");

            /// <summary>ایمیل بیشتر از ۲۵ کاراکتر است</summary>
            public static AppError TooLong =>
                AppError.Validation(code: "Identity.Email.TooLong", defaultMessage: "Email address must not exceed 255 characters.");

            /// <summary>فرمت ایمیل معتبر نیست</summary>
            public static AppError InvalidFormat =>
                AppError.Validation(code: "Identity.Email.InvalidFormat", defaultMessage: "Email address format is invalid.");
        }

        #endregion

        #region MobileNumber

        public static class MobileNumber
        {
            /// <summary>شماره تلفن خالی یا null ارسال شده</summary>
            public static AppError Empty =>
                AppError.Validation(code: "Identity.MobileNumber.Empty", defaultMessage: "Mobile number cannot be empty.");

            /// <summary>فرمت شماره تلفن معتبر نیست</summary>
            public static AppError InvalidFormat =>
                AppError.Validation(code: "Identity.MobileNumber.InvalidFormat", defaultMessage: "Mobile number format is invalid.");

            /// <summary>شماره یک موبایل ایرانی معتبر نیست</summary>
            public static AppError InvalidIranianMobile =>
                AppError.Validation(code: "Identity.MobileNumber.InvalidIranianMobile", defaultMessage: "Mobile number must be a valid Iranian mobile number (+98 format).");
        }

        #endregion

        #region NationalCode

        public static class NationalCode
        {
            /// <summary>کد ملی خالی یا null ارسال شده</summary>
            public static AppError Empty =>
                AppError.Validation(code: "Identity.NationalCode.Empty", defaultMessage: "National code cannot be empty.");

            /// <summary>فرمت کد ملی معتبر نیست (باید ۱۰ رقم باشد)</summary>
            public static AppError InvalidFormat =>
                AppError.Validation(code: "Identity.NationalCode.InvalidFormat", defaultMessage: "National code must be exactly 10 digits.");

            /// <summary>کد ملی از نظر الگوریتم اعتبارسنجی ایران معتبر نیست</summary>
            public static AppError InvalidChecksum =>
                AppError.Validation(code: "Identity.NationalCode.InvalidChecksum", defaultMessage: "National code is not valid according to the Iranian national code algorithm.");

            /// <summary>کد ملی تکراری (مثلاً ۰۰۰) که معتبر نیستند</summary>
            public static AppError RepetitiveDigits =>
                AppError.Validation(code: "Identity.NationalCode.RepetitiveDigits", defaultMessage: "National code cannot consist of all identical digits.");
        }

        #endregion

        #region UserName

        public static class UserName
        {
            /// <summary>نام کاربری خالی یا null ارسال شده</summary>
            public static AppError Empty =>
                AppError.Validation(code: "Identity.UserName.Empty", defaultMessage: "Username cannot be empty.");

            /// <summary>نام کاربری کوتاه‌تر از حد مجاز است</summary>
            public static AppError TooShort =>
                AppError.Validation(code: "Identity.UserName.TooShort", defaultMessage: "Username must be at least 3 characters.");

            /// <summary>نام کاربری بلندتر از حد مجاز است</summary>
            public static AppError TooLong =>
                AppError.Validation(code: "Identity.UserName.TooLong", defaultMessage: "Username must not exceed 50 characters.");

            /// <summary>نام کاربری حاوی کاراکترهای غیرمجاز است</summary>
            public static AppError InvalidCharacters =>
                AppError.Validation(code: "Identity.UserName.InvalidCharacters", defaultMessage: "Username can only contain letters, digits, underscores and hyphens.");
        }

        #endregion

        #region FullName

        public static class FullName
        {
            /// <summary>نام خالی یا null ارسال شده</summary>
            public static AppError FirstNameEmpty =>
                AppError.Validation(
                    code: "Identity.FullName.FirstNameEmpty",
                    defaultMessage: "First name cannot be empty.");

            /// <summary>نام خانوادگی خالی یا null ارسال شده</summary>
            public static AppError LastNameEmpty =>
                AppError.Validation(
                    code: "Identity.FullName.LastNameEmpty",
                    defaultMessage: "Last name cannot be empty.");

            /// <summary>نام بیشتر از حد مجاز است</summary>
            public static AppError FirstNameTooLong =>
                AppError.Validation(
                    code: "Identity.FullName.FirstNameTooLong",
                    defaultMessage: "First name must not exceed 100 characters.");

            /// <summary>نام خانوادگی بیشتر از حد مجاز است</summary>
            public static AppError LastNameTooLong =>
                AppError.Validation(
                    code: "Identity.FullName.LastNameTooLong",
                    defaultMessage: "Last name must not exceed 100 characters.");
        }

        #endregion

        #region TenantId

        public static class TenantId
        {
            /// <summary>مقدار TenantId خالی یا null است</summary>
            public static AppError Empty =>
                AppError.Validation(
                    code: "Identity.TenantId.Empty",
                    defaultMessage: "Tenant id cannot be empty.");

            /// <summary>مقدار TenantId یک Guid معتبر نیست</summary>
            public static AppError InvalidFormat =>
                AppError.Validation(
                    code: "Identity.TenantId.InvalidFormat",
                    defaultMessage: "Tenant id format is invalid.");
        }

        #endregion

        #region UserId

        public static class UserId
        {
            /// <summary>مقدار UserId خالی یا null است</summary>
            public static AppError Empty =>
                AppError.Validation(
                    code: "Identity.UserId.Empty",
                    defaultMessage: "User id cannot be empty.");
        }

        #endregion
    }

}
