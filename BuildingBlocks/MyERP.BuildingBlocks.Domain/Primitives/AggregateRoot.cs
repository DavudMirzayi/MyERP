using MyERP.BuildingBlocks.Domain.Exceptions;
using MyERP.BuildingBlocks.Domain.Rules;

namespace MyERP.BuildingBlocks.Domain.Primitives
{

    /// <summary>
    /// کلاس پایه برای Aggregate Root ها در DDD.
    /// Aggregate Root تنها نقطه‌ی ورود به یک Aggregate است.
    /// هیچ کد خارجی نباید مستقیماً به Entity های داخل Aggregate دسترسی داشته باشد.
    /// این کلاس مسئول نگهداری و انتشار Domain Event ها نیز هست.
    /// </summary>
    /// <typeparam name="TId">نوع شناسه‌ی Aggregate Root</typeparam>
    public abstract class AggregateRoot<TId> : Entity<TId> , IHasDomainEvents where TId : notnull
    {
        /// <summary>
        /// لیست داخلی Domain Event هایی که در طول عملیات روی این Aggregate رخ داده‌اند.
        /// این رویدادها پس از Commit شدن Unit of Work منتشر می‌شوند.
        /// </summary>
        private readonly List<IDomainEvent> _domainEvents = [];

        /// <summary>
        /// لیست فقط‌خواندنی Domain Event ها برای دسترسی خارجی.
        /// Infrastructure لایه این لیست را می‌خواند و رویدادها را dispatch می‌کند.
        /// </summary>
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        /// <summary>
        /// سازنده‌ی پیش‌فرض برای EF Core.
        /// </summary>
        protected AggregateRoot() { }

        /// <summary>
        /// سازنده‌ی اصلی.
        /// </summary>
        /// <param name="id">شناسه‌ی Aggregate Root</param>
        protected AggregateRoot(TId id) : base(id) { }

        /// <summary>
        /// ثبت یک Domain Event جدید.
        /// این متد باید از داخل متدهای Aggregate فراخوانی شود،
        /// نه از خارج. مثلاً وقتی سفارش تأیید می‌شود، رویداد OrderConfirmed ثبت می‌شود.
        /// </summary>
        /// <param name="domainEvent">رویداد دامنه‌ای که باید ثبت شود</param>
        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// پاک کردن تمام Domain Event های ثبت‌شده.
        /// این متد پس از dispatch شدن رویدادها توسط Infrastructure فراخوانی می‌شود
        /// تا از dispatch مجدد جلوگیری شود.
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        protected static void CheckRule(IBusinessRule rule)
        {
            if (rule.IsBroken())
                throw new BusinessRuleValidationException(rule);
        }

    }

}
