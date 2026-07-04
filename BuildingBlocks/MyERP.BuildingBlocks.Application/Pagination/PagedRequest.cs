using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Pagination
{

    /// <summary>
    /// کلاس پایه برای Query های صفحه‌بندی‌شده.
    /// Query های لیستی باید از این کلاس ارث ببرند.
    /// </summary>
    public abstract class PagedRequest
    {
        private int _pageNumber = 1;
        private int _pageSize = 20;

        /// <summary>شماره‌ی صفحه (از 1 شروع می‌شود)</summary>
        public int PageNumber
        {
            get => _pageNumber;
            init => _pageNumber = value < 1 ? 1 : value;
        }

        /// <summary>تعداد آیتم در هر صفحه (حداکثر 100)</summary>
        public int PageSize
        {
            get => _pageSize;
            init => _pageSize = value > 100 ? 100 : value < 1 ? 20 : value;
        }

        /// <summary>تعداد رکوردهایی که باید Skip شوند</summary>
        public int Skip => (PageNumber - 1) * PageSize;
    }

}
