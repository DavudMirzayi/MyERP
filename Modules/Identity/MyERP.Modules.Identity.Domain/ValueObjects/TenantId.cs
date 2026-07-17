using MyERP.BuildingBlocks.Domain.ValueObjects.Base;

/// <summary>
/// شناسه‌ی مستأجر (Tenant) - یک شرکت ثبت‌شده در سیستم
/// </summary>
namespace MyERP.Modules.Identity.Domain.ValueObjects
{
    public sealed class TenantId : StronglyTypedId
    {
        private TenantId(Guid value) : base(value) { }

        public static TenantId Create(Guid value) => new(value);
        public static TenantId New() => new(NewId());
    }
}
