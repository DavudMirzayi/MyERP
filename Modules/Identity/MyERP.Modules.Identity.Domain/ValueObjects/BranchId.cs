using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// شناسه‌ی شعبه‌ی یک Tenant
    /// </summary>
    public sealed class BranchId : StronglyTypedId
    {
        private BranchId(Guid value) : base(value) { }

        public static BranchId Create(Guid value) => new(value);
        public static BranchId New() => new(NewId());
    }

}
