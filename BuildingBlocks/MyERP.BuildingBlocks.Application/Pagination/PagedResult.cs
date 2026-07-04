using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Pagination
{

    /// <summary>
    /// نتیجه‌ی یک Query صفحه‌بندی‌شده.
    /// شامل داده‌های صفحه‌ی جاری و اطلاعات صفحه‌بندی است.
    /// </summary>
    public sealed class PagedResult<T>
    {
        /// <summary>داده‌های صفحه‌ی جاری</summary>
        public IReadOnlyList<T> Items { get; }

        /// <summary>شماره‌ی صفحه‌ی جاری</summary>
        public int PageNumber { get; }

        /// <summary>تعداد آیتم در هر صفحه</summary>
        public int PageSize { get; }

        /// <summary>تعداد کل رکوردها</summary>
        public int TotalCount { get; }

        /// <summary>تعداد کل صفحات</summary>
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

        /// <summary>آیا صفحه‌ی قبلی وجود دارد؟</summary>
        public bool HasPreviousPage => PageNumber > 1;

        /// <summary>آیا صفحه‌ی بعدی وجود دارد؟</summary>
        public bool HasNextPage => PageNumber < TotalPages;

        public PagedResult(IReadOnlyList<T> items, int pageNumber, int pageSize, int totalCount)
        {
            Items = items;
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        /// <summary>
        /// Factory Method برای ساخت PagedResult از یک لیست و اطلاعات صفحه‌بندی.
        /// </summary>
        public static PagedResult<T> Create(
            IReadOnlyList<T> items,
            int pageNumber,
            int pageSize,
            int totalCount) => new(items, pageNumber, pageSize, totalCount);

        /// <summary>
        /// نتیجه‌ی خالی برای حالتی که هیچ رکوردی یافت نشد.
        /// </summary>
        public static PagedResult<T> Empty(int pageNumber, int pageSize) =>
            new([], pageNumber, pageSize, 0);
    }

}
