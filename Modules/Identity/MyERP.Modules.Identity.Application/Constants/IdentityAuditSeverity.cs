using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Modules.Identity.Application.Constants
{
    /// <summary>
    /// سطح اهمیت رخدادهای Audit.
    /// 
    /// این مقدار برای گزارش‌گیری، مانیتورینگ و Alerting کاربرد دارد.
    /// </summary>
    public static class IdentityAuditSeverity
    {
        public const string Information = "Information";
        public const string Warning = "Warning";
        public const string Error = "Error";
        public const string Critical = "Critical";
    }

}
