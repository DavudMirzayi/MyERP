using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{
    /// <summary>
    /// خطای قفل شدن حساب کاربری
    /// </summary>

    public sealed class AccountLockedException : DomainException
    {
        /// <summary>
        /// Stable, language-neutral error code.
        /// </summary>
        public const string ErrorCode = "Identity.User.AccountLocked";

        /// <summary>
        /// The UTC date/time until which the account is locked, if available.
        /// </summary>
        public DateTime? LockoutEndUtc { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountLockedException"/> class.
        /// </summary>
        public AccountLockedException(DateTime? lockoutEndUtc = null) : base(code: ErrorCode, parameters: CreateParameters(lockoutEndUtc))
        {
            LockoutEndUtc = lockoutEndUtc;
        }

        private static IReadOnlyDictionary<string, object?> CreateParameters(DateTime? lockoutEndUtc)
        {
            return new Dictionary<string, object?>
            {
                ["LockoutEndUtc"] = lockoutEndUtc
            };
        }
    }


}
