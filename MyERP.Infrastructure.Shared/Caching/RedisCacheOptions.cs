using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Caching
{

    public sealed class RedisCacheOptions
    {
        public const string SectionName = "Redis";

        /// <summary>Connection String مثل: localhost:6379</summary>
        public string ConnectionString { get; init; } = string.Empty;

        /// <summary>Prefix برای جلوگیری از تداخل کلیدها بین ماژول‌ها</summary>
        public string KeyPrefix { get; init; } = "myerp";

        /// <summary>TTL پیش‌فرض اگر در SetAsync مقدار داده نشود</summary>
        public TimeSpan DefaultExpiry { get; init; } = TimeSpan.FromMinutes(10);
    }

}
