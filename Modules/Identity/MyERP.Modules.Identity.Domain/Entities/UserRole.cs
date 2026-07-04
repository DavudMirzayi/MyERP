using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    /// <summary>
    /// نگاشت کاربر به نقش. یک موجودیت داخلی تحت Aggregate User.
    /// </summary>
    public sealed class UserRole : Entity<Guid>
    {
        /// <summary>شناسه یکتای انتساب (جهت ذخیره‌سازی)</summary>
        public Guid Id { get; private set; }

        /// <summary>شناسه کاربر مالک</summary>
        public UserId UserId { get; private set; }

        /// <summary>شناسه نقش تخصیص‌داده‌شده</summary>
        public RoleId RoleId { get; private set; }


        #region Ctor

        // سازنده internal برای کنترل از طریق User
        internal UserRole(UserId userId, RoleId roleId)
        {
            Id = Guid.NewGuid();
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            RoleId = roleId ?? throw new ArgumentNullException(nameof(roleId));
        }

        // سازنده بدون پارامتر برای EF Core
        private UserRole() { }

        #endregion
    }

}
