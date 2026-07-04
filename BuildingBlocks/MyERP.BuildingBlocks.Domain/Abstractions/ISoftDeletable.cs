using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Abstractions
{

    /// <summary>
    /// اینترفیس برای Entity هایی که به‌جای حذف فیزیکی، به‌صورت منطقی حذف می‌شوند.
    /// Soft Delete یعنی رکورد از دیتابیس پاک نمی‌شود بلکه IsDeleted = true می‌شود.
    /// این رویکرد برای ERP ضروری است چون:
    /// 1. امکان بازیابی داده وجود دارد
    /// 2. یکپارچگی تاریخچه حفظ می‌شود
    /// 3. گزارش‌های حسابداری دچار مشکل نمی‌شوند
    /// EF Core Global Query Filter به‌صورت خودکار رکوردهای حذف‌شده را فیلتر می‌کند.
    /// </summary>
    public interface ISoftDeletable
    {
        /// <summary>
        /// آیا این رکورد حذف شده است؟
        /// EF Core Global Query Filter رکوردهایی با IsDeleted = true را از نتایج حذف می‌کند.
        /// </summary>
        bool IsDeleted { get; set; }

        /// <summary>
        /// تاریخ و زمان حذف منطقی رکورد.
        /// </summary>
        DateTime? DeletedAtUtc { get; set; }

        /// <summary>
        /// شناسه‌ی کاربری که رکورد را حذف کرده است.
        /// </summary>
        Guid? DeletedBy { get; set; }
    }

}
