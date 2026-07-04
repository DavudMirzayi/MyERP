namespace MyERP.BuildingBlocks.Application.Abstractions.Caching
{

    /// <summary>
    /// سرویس کش توزیع‌شده.
    /// پیاده‌سازی پشت این اینترفیس می‌تواند Redis، Memory یا هر Provider دیگری باشد.
    /// </summary>
    public interface ICacheService
    {
        /// <summary>دریافت مقدار از کش. در صورت نبود، null برمی‌گرداند.</summary>
        Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

        /// <summary>ذخیره مقدار در کش با TTL اختیاری.</summary>
        Task SetAsync<T>(
            string key,
            T value,
            TimeSpan? expiry = null,
            CancellationToken cancellationToken = default);

        /// <summary>حذف یک کلید از کش.</summary>
        Task RemoveAsync(string key, CancellationToken cancellationToken = default);

        /// <summary>حذف گروهی کلیدها بر اساس Prefix (برای Cache Invalidation).</summary>
        Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);

        /// <summary>
        /// الگوی Cache-Aside: اگر کش موجود بود برگردان،
        /// وگرنه factory را اجرا کن، نتیجه را کش کن و برگردان.
        /// </summary>
        Task<T> GetOrSetAsync<T>(
            string key,
            Func<CancellationToken, Task<T>> factory,
            TimeSpan? expiry = null,
            CancellationToken cancellationToken = default);

    }


    ///// <summary>
    ///// اینترفیس سرویس کش.
    ///// پیاده‌سازی در Infrastructure از Redis (StackExchange.Redis) استفاده می‌کند.
    ///// </summary>
    //public interface ICacheService
    //{
    //    /// <summary>
    //    /// دریافت مقدار از کش.
    //    /// اگر کلید وجود نداشته باشد، null برمی‌گردد.
    //    /// </summary>
    //    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    //    /// <summary>
    //    /// ذخیره‌ی مقدار در کش با زمان انقضا.
    //    /// </summary>
    //    Task SetAsync<T>(
    //        string key,
    //        T value,
    //        TimeSpan? expiry = null,
    //        CancellationToken cancellationToken = default);

    //    /// <summary>
    //    /// حذف یک کلید از کش.
    //    /// </summary>
    //    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    //    /// <summary>
    //    /// حذف تمام کلیدهایی که با یک Prefix شروع می‌شوند.
    //    /// مثال: حذف تمام کش‌های مربوط به یک ماژول.
    //    /// </summary>
    //    Task RemoveByPrefixAsync(string prefix, CancellationToken cancellationToken = default);

    //    /// <summary>
    //    /// دریافت از کش؛ اگر وجود نداشت، factory را اجرا کرده و نتیجه را کش می‌کند.
    //    /// الگوی Cache-Aside.
    //    /// </summary>
    //    Task<T> GetOrSetAsync<T>(
    //        string key,
    //        Func<CancellationToken, Task<T>> factory,
    //        TimeSpan? expiry = null,
    //        CancellationToken cancellationToken = default);
    //}

}
