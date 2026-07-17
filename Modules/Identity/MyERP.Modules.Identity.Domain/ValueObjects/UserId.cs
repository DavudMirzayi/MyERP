using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

/// <summary>
/// شناسه‌ی منحصر‌به‌فرد کاربر در سیستم (Guid v7)
/// </summary>
namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    public sealed class UserId : StronglyTypedId
    {
        private UserId(Guid value) : base(value) { }

        public static UserId Create(Guid value) => new(value);

        public static UserId New() => new(NewId());
    }

}
