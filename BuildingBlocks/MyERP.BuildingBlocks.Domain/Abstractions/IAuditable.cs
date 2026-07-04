
using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Abstractions
{

    /// <summary>
    /// اینترفیس برای Entity هایی که باید اطلاعات Audit داشته باشند.
    /// هر Entity که این اینترفیس را پیاده‌سازی کند، به‌صورت خودکار
    /// توسط EF Core Interceptor مقادیر CreatedAt، CreatedBy و ... را دریافت می‌کند.
    /// این اطلاعات برای ردیابی تغییرات و گزارش‌گیری حسابرسی ضروری است.
    /// </summary>
    public interface IAuditable
    {
        /// <summary>
        /// تاریخ و زمان ایجاد رکورد به UTC.
        /// </summary>
        DateTime CreatedAtUtc { get; set; }

        /// <summary>
        /// شناسه‌ی کاربری که رکورد را ایجاد کرده است.
        /// </summary>
        Guid? CreatedBy { get; set; }

        /// <summary>
        /// تاریخ و زمان آخرین ویرایش رکورد به UTC.
        /// null یعنی رکورد هنوز ویرایش نشده است.
        /// </summary>
        DateTime? UpdatedAtUtc { get; set; }

        /// <summary>
        /// شناسه‌ی کاربری که آخرین ویرایش را انجام داده است.
        /// </summary>
        Guid? UpdatedBy { get; set; }
    }

}
