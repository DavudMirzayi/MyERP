using MyERP.Modules.Identity.Application.Models.Authentication;

namespace MyERP.Modules.Identity.Application.Abstractions.Security
{
    public interface IPasswordHasher
    {
        /// <summary>
        /// هش کردن رمز عبور با salt تصادفی
        /// </summary>
        /// <param name="password">رمز عبور خام</param>
        /// <returns>رمز عبور هش شده (شامل salt)</returns>
        string HashPassword(string password);


        /// <summary>
        /// تأیید صحت رمز عبور
        /// </summary>
        /// <param name="password">رمز عبور خام وارد شده توسط کاربر</param>
        /// <param name="hash">رمز عبور هش شده ذخیره شده در دیتابیس</param>
        /// <returns>true اگر رمز عبور صحیح باشد</returns>
        PasswordVerificationResult VerifyPassword(string hashedPassword, string providedPassword);


        /// <summary>
        /// بررسی نیاز به Rehash (اگر تنظیمات امنیتی تغییر کرده باشد)
        /// </summary>
        /// <param name="hash">رمز عبور هش شده</param>
        /// <returns>true اگر نیاز به هش مجدد باشد</returns>
        bool NeedsRehash(string hash);
    }
}
