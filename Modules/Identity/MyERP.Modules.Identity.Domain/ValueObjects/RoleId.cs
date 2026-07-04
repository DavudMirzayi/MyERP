using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// شناسه‌ی دایمی نقش (Role) که به‌صورت سراسری تعریف می‌شود
    /// </summary>
    public sealed class RoleId : StronglyTypedId
    {
        private RoleId(Guid value) : base(value) { }

        public static RoleId Create(Guid value) => new(value);
        public static RoleId New() => new(NewId());
    }
}
