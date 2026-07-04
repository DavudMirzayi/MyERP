using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Common.Exceptions
{


    /// <summary>
    /// زمانی پرتاب می‌شود که عملیات به دلیل تعارض با وضعیت فعلی سیستم امکان‌پذیر نیست.
    /// مثال: ثبت کد تکراری، Optimistic Concurrency Conflict.
    /// در API Layer به HTTP 409 تبدیل می‌شود.
    /// </summary>
    public sealed class ConflictException : ApplicationException
    {
        public ConflictException(string message)
            : base(message) { }

        /// <summary>
        /// ساخت Exception برای تعارض در فیلد خاص.
        /// </summary>
        public ConflictException(string entityName, string fieldName, object value)
            : base($"موجودیت '{entityName}' با مقدار '{value}' در فیلد '{fieldName}' از قبل وجود دارد.") { }
    }

}
