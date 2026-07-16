using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Entities
{
    /// <summary>
    /// نگاشت کاربر به نقش. یک موجودیت داخلی تحت Aggregate User.
    /// </summary>
    public sealed class UserRole : Entity<Guid>
    {
        public UserId UserId { get; private set; }
        public RoleId RoleId { get; private set; }

        #region Ctor

        private UserRole() { }

        internal UserRole(UserId userId, RoleId roleId) : base(Guid.NewGuid())
        {
            UserId = userId ?? throw new ArgumentNullException(nameof(userId));
            RoleId = roleId ?? throw new ArgumentNullException(nameof(roleId));
        }

        #endregion
    }

}
