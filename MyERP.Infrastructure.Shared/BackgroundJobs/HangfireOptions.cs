using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.BackgroundJobs
{

    public sealed class HangfireOptions
    {
        public const string SectionName = "Hangfire";

        /// <summary>Connection String پایگاه داده Hangfire (می‌تواند جدا از DB اصلی باشد)</summary>
        public string ConnectionString { get; init; } = string.Empty;

        /// <summary>تعداد Worker Thread های موازی</summary>
        public int WorkerCount { get; init; } = 5;

        /// <summary>نمایش Dashboard در محیط Development</summary>
        public bool EnableDashboard { get; init; } = true;

        /// <summary>Prefix برای جداسازی Jobها بین محیط‌های مختلف</summary>
        public string SchemaName { get; init; } = "hangfire";
    }

}
