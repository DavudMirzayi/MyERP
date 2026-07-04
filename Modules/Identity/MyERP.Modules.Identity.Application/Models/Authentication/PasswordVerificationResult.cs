namespace MyERP.Modules.Identity.Application.Models.Authentication
{
    public enum PasswordVerificationResult
    {
        Failed = 0,

        /// <summary>
        /// پسورد معتبر است و Hash فعلی هم نیاز به ارتقا ندارد.
        /// </summary>
        Success = 1,

        /// <summary>
        /// پسورد معتبر است، اما Hash قدیمی است و بهتر است دوباره با الگوریتم جدید Hash شود.
        /// </summary>
        SuccessRehashNeeded = 2
    }

}
