//برای جمع‌آوری خودکار رویدادها از ChangeTracker بدون نقض معماری، بهترین راه این است که یک Interface سبک در BuildingBlocks تعریف کنیم.
namespace MyERP.BuildingBlocks.Domain.Primitives
{
    public interface IDomainEventsAccessor
    {
        IReadOnlyList<IDomainEvent> GetDomainEvents();
        void ClearDomainEvents();
    }

}
