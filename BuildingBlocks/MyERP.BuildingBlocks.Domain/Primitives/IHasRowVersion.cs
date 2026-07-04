using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Domain.Primitives
{

    /// <summary>
    /// اینترفیس برای Entity هایی که نیاز به Optimistic Concurrency Control دارند.
    /// وقتی دو کاربر همزمان یک رکورد را ویرایش می‌کنند، EF Core با مقایسه‌ی
    /// RowVersion تشخیص می‌دهد که رکورد تغییر کرده و DbUpdateConcurrencyException پرتاب می‌کند.
    /// این مکانیزم از بازنویسی تغییرات یکدیگر جلوگیری می‌کند.
    /// </summary>
    public interface IHasRowVersion
    {
        /// <summary>
        /// مقدار نسخه‌ی ردیف که توسط دیتابیس به‌صورت خودکار به‌روز می‌شود.
        /// EF Core این فیلد را به‌عنوان ConcurrencyToken تنظیم می‌کند.
        /// </summary>
        byte[] RowVersion { get; set; }
    }

}
