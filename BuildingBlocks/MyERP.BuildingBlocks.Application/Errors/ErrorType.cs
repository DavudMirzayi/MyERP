namespace MyERP.BuildingBlocks.Application.Errors
{
    /// <summary>
    /// نوع خطا را مشخص می‌کند تا لایه‌های بالاتر (API) بتوانند
    /// HTTP Status Code مناسب را برگردانند.
    /// </summary>
    public enum ErrorType
    {
        /// <summary>بدون خطا</summary>
        None,

        /// <summary>خطای عمومی</summary>
        Failure,

        /// <summary>خطای اعتبارسنجی ورودی — HTTP 400</summary>
        Validation,

        /// <summary>منبع درخواست‌شده یافت نشد — HTTP 404</summary>
        NotFound,

        /// <summary>تعارض با وضعیت فعلی — HTTP 409</summary>
        Conflict,

        /// <summary>دسترسی غیرمجاز — HTTP 403</summary>
        Forbidden,

        /// <summary>احراز هویت نشده — HTTP 401</summary>
        Unauthorized,

        /// <summary>نقض قانون کسب‌وکار — HTTP 422</summary>
        BusinessRule,

        /// <summary>خطای غیرمنتظره‌ی سیستمی — HTTP 500</summary>
        Unexpected,

        /// <summary>/// Error returned from external service. /// </summary>
        External,

        /// <summary> /// Timeout occurred. /// </summary>
        Timeout,

        TooManyRequests
    }

}
