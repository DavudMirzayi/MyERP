using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Common.Exceptions
{

    /// <summary>
    /// کلاس پایه برای تمام Exception های لایه‌ی Application.
    /// این Exception ها نشان‌دهنده‌ی خطاهای قابل پیش‌بینی هستند (not bugs).
    /// </summary>
    public abstract class ApplicationException : Exception
    {
        protected ApplicationException(string message)
            : base(message) { }
    }

}
