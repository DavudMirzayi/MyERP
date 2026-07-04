namespace MyERP.BuildingBlocks.Application.Abstractions.Messaging
{

    /// <summary>
    /// Query هایی که این اینترفیس را پیاده‌سازی کنند، توسط CachingBehavior کش می‌شوند.
    /// </summary>
    public interface ICacheable
    {
        /// <summary>کلید یکتای کش — معمولاً شامل پارامترهای Query</summary>
        string CacheKey { get; }

        /// <summary>مدت اعتبار کش. null = از DefaultExpiry استفاده می‌شود.</summary>
        TimeSpan? Expiry => null;
    }

} 
