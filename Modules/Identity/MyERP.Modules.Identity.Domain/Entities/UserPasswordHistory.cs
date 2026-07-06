using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    /// <summary>
    /// تاریخچه رمزهای عبور کاربر
    /// برای جلوگیری از استفاده مجدد رمزهای قبلی (Password Reuse Policy)
    /// </summary>
    public sealed class UserPasswordHistory : Entity<Guid>
    {
        public UserId UserId { get; private set; }

        /// <summary>
        /// رمز عبور هش شده
        /// </summary>
        public string PasswordHash { get; private set; }

        /// <summary>
        /// تاریخ تنظیم این رمز عبور
        /// </summary>
        public DateTime CreatedAtUtc { get; private set; }

        /// <summary>
        /// سازنده داخلی برای ساخت توسط Aggregate Root
        /// </summary>
        internal UserPasswordHistory(UserId userId, string passwordHash)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            PasswordHash = passwordHash;
            CreatedAtUtc = DateTime.UtcNow;
        }

        // سازنده خالی برای EF Core
        private UserPasswordHistory() { }
    }


    //public sealed class UserPasswordHistory1 : Entity<Guid>
    //{
    //    public Guid Id { get; private set; }
    //    public UserId UserId { get; private set; }
    //    public string PasswordHash { get; private set; }
    //    public DateTime CreatedAtUtc { get; private set; }

    //    internal UserPasswordHistory1(UserId userId, string passwordHash)
    //    {
    //        Id = Guid.NewGuid();
    //        UserId = userId ?? throw new ArgumentNullException(nameof(userId));
    //        PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
    //        CreatedAtUtc = DateTime.UtcNow;
    //    }

    //    // سازنده بدون پارامتر برای EF Core
    //    private UserPasswordHistory1() { }
    //}

}
