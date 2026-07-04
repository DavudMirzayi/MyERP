using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Messaging
{
 
    public sealed class MessageBusOptions
    {
        public const string SectionName = "MessageBus";

        public string Host { get; init; } = "localhost";
        public int Port { get; init; } = 5672;
        public string VirtualHost { get; init; } = "/";
        public string Username { get; init; } = "guest";
        public string Password { get; init; } = "guest";

        /// <summary>نام سرویس — برای نام‌گذاری Queue</summary>
        public string ServiceName { get; init; } = "myerp";

        /// <summary>تعداد تلاش مجدد در صورت خطا</summary>
        public int RetryCount { get; init; } = 3;

        /// <summary>فاصله بین تلاش‌های مجدد (ثانیه)</summary>
        public int RetryIntervalSeconds { get; init; } = 5;

        /// <summary>تعداد پیام‌های موازی قابل پردازش</summary>
        public int ConcurrencyLimit { get; init; } = 10;
    }

}
