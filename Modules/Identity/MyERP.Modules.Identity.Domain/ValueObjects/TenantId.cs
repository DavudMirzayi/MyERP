using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    /// <summary>
    /// شناسه‌ی مستأجر (Tenant) - یک شرکت ثبت‌شده در سیستم
    /// </summary>
    public sealed class TenantId : StronglyTypedId
    {
        private TenantId(Guid value) : base(value) { }

        public static TenantId Create(Guid value) => new(value);
        public static TenantId New() => new(NewId());
    }
}
