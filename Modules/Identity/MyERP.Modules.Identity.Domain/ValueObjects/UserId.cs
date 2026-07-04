using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{

    /// <summary>
    /// شناسه‌ی منحصر‌به‌فرد کاربر در سیستم (Guid v7)
    /// </summary>
    public sealed class UserId : StronglyTypedId
    {
        private UserId(Guid value) : base(value) { }

        /// <summary>
        /// ساخت یک UserId جدید بر اساس Guid خام
        /// </summary>
        public static UserId Create(Guid value) => new(value);

        /// <summary>
        /// ساخت یک UserId کاملاً جدید (Guid v7)
        /// </summary>
        public static UserId New() => new(NewId());
    }

}
