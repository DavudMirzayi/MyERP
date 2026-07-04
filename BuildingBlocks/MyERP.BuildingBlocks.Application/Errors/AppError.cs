using System.Collections.ObjectModel;

namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Represents a standardized, language-neutral application error.
    /// This type must not contain localized messages or infrastructure-specific logic.
    /// </summary>
    public sealed record AppError
    {
        /// <summary>
        /// Represents the absence of an error.
        /// Used only for successful Result objects.
        /// </summary>
        public static readonly AppError None = new(code: "General.None", type: ErrorType.None);

        /// <summary>
        /// Represents a generic unexpected system error.
        /// </summary>
        public static readonly AppError UnexpectedSystemError = new(code: "System.UnexpectedError", type: ErrorType.Unexpected, defaultMessage: "An unexpected error occurred.");

        /// <summary>
        /// Unique, stable and language-neutral error code.
        /// Example: Identity.User.NotFound
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Error category used for HTTP status code mapping and client behavior.
        /// </summary>
        public ErrorType Type { get; }

        /// <summary>
        /// Optional fallback message used when no localized resource is found.
        /// This value should not be treated as the final user-facing message.
        /// </summary>
        public string? DefaultMessage { get; }

        /// <summary>
        /// Parameters used to format localized messages.
        /// Example: User with id {UserId} was not found.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Parameters { get; }

        /// <summary>
        /// Optional metadata for diagnostics, logging or client-specific handling.
        /// Metadata should not contain sensitive information.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Metadata { get; }

        private AppError(string code, ErrorType type, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Error code cannot be null or empty.", nameof(code));

            Code = code;
            Type = type;
            DefaultMessage = defaultMessage;
            Parameters = parameters ?? EmptyDictionary.Instance;
            Metadata = metadata ?? EmptyDictionary.Instance;
        }

        /// <summary>
        /// Creates a custom error.
        /// Prefer module-specific error catalogs over direct usage of this method.
        /// </summary>
        public static AppError Create(string code, ErrorType type, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, type, defaultMessage, parameters, metadata);

        public static AppError Failure(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Failure, defaultMessage, parameters, metadata);



        /// <summary>
        /// Creates a validation error.
        /// Usually used for request validation failures.
        /// </summary>
        public static AppError Validation(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Validation, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates a not found error.
        /// Used when a requested resource does not exist.
        /// </summary>
        public static AppError NotFound(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.NotFound, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates a conflict error.
        /// Used for duplicate data, concurrency conflicts or invalid state transitions.
        /// </summary>
        public static AppError Conflict(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Conflict, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates a forbidden error.
        /// Used when the user is authenticated but not allowed to perform the action.
        /// </summary>
        public static AppError Forbidden(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Forbidden, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates an unauthorized error.
        /// Used when authentication is missing or invalid.
        /// </summary>
        public static AppError Unauthorized(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Unauthorized, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates a business rule violation error.
        /// Used when a domain invariant or business rule is broken.
        /// </summary>
        public static AppError BusinessRule(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.BusinessRule, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates an external dependency error.
        /// Used when another service, gateway or provider fails.
        /// </summary>
        public static AppError External(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.External, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates a timeout error.
        /// Used when an operation exceeds its allowed execution time.
        /// </summary>
        public static AppError Timeout(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Timeout, defaultMessage, parameters, metadata);

        /// <summary>
        /// Creates an unexpected error.
        /// Used for unhandled or unknown failures.
        /// </summary>
        public static AppError Unexpected(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Unexpected, defaultMessage, parameters, metadata);

        public static AppError TooManyAttempts(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.TooManyRequests, defaultMessage, parameters, metadata);
    
        public static class EmptyDictionary
        {
            internal static readonly IReadOnlyDictionary<string, object?> Instance =
                new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>());
        }


    }


}

///////////----------------
///// <summary>
///// نمایانگر یک خطا در سیستم.
///// به‌جای throw کردن Exception برای خطاهای کسب‌وکار،
///// از این کلاس استفاده می‌شود تا جریان خطا صریح و قابل کنترل باشد.
///// </summary>
//public sealed record Error
//{
//    /// <summary>
//    /// کد یکتای خطا برای شناسایی برنامه‌نویسی.
//    /// مثال: "Order.NotFound"، "Invoice.AlreadyPaid"
//    /// </summary>
//    public string Code { get; }

//    /// <summary>
//    /// نوع خطا برای تعیین HTTP Status Code در لایه‌ی API.
//    /// </summary>
//    public ErrorType Type { get; }

//    /// <summary>
//    /// پیام پیش‌فرض (معمولاً انگلیسی)
//    /// </summary>
//    public string DefaultMessage { get; }

//    /// <summary>
//    /// پارامترهای پیام برای جایگزینی در Localization
//    /// </summary>
//    public IReadOnlyDictionary<string, object>? Parameters { get; }

//    /// <summary>
//    /// اطلاعات تکمیلی اختیاری درباره‌ی خطا.
//    /// مثلاً نام فیلد اشتباه یا مقدار نامعتبر.
//    /// </summary>
//    public IReadOnlyDictionary<string, object>? Metadata { get; }


//    private Error(string code, ErrorType type, string defaultMessage, IReadOnlyDictionary<string, object>? parameters = null, IReadOnlyDictionary<string, object>? metadata = null)
//    {
//        Code = code; //?? throw new ArgumentNullException(nameof(code));
//        Type = type;
//        DefaultMessage = defaultMessage;// ?? throw new ArgumentNullException(nameof(defaultMessage));
//        Parameters = parameters ?? EmptyDictionary.Instance;
//        Metadata =  metadata ?? EmptyDictionary.Instance;
//    }

//    /// <summary>
//    /// ساخت خطا با پارامترهای Localization
//    /// </summary>
//    public static Error Create(string code, ErrorType type, string defaultMessage, IReadOnlyDictionary<string, object>? parameters = null, IReadOnlyDictionary<string, object>? metadata = null) =>
//        new(code, type, defaultMessage, parameters, metadata);


//    /// <summary>
//    /// ساخت خطای اعتبارسنجی.
//    /// </summary>
//    public static Error Validation(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object>? parameters = null, IReadOnlyDictionary<string, object>? metadata = null) =>
//        new(code, ErrorType.Validation, defaultMessage, parameters, metadata);


//    /// <summary>
//    /// ساخت خطای «یافت نشد».
//    /// </summary>
//    public static Error NotFound(string code, string? message = null, IReadOnlyDictionary<string, object?>? parameters = null)
//        => new(code, ErrorType.NotFound, message, parameters);

//    /// <summary>
//    /// ساخت خطای تعارض.
//    /// </summary>
//    public static Error Conflict(string code, string? message = null, IReadOnlyDictionary<string, object?>? parameters = null)
//        => new(code, ErrorType.Conflict, message, parameters);

//    /// <summary>
//    /// ساخت خطای دسترسی غیرمجاز.
//    /// </summary>
//    public static Error Forbidden(string code, string defaultMessage, Dictionary<string, object>? parameters = null) =>
//        new(code, ErrorType.Forbidden, defaultMessage, parameters);

//    /// <summary>
//    /// ساخت خطای احراز هویت نشده.
//    /// </summary>
//    public static Error Unauthorized(string code, string defaultMessage, Dictionary<string, object>? parameters = null) =>
//        new(code, ErrorType.Unauthorized, defaultMessage, parameters);

//    /// <summary>
//    /// ساخت خطای نقض قانون کسب‌وکار.
//    /// </summary>
//    public static Error BusinessRule(string code, string? message = null, IReadOnlyDictionary<string, object?>? parameters = null)
//        => new(code, ErrorType.BusinessRule, message, parameters);

//    /// <summary>
//    /// ساخت خطای غیرمنتظره‌ی سیستمی.
//    /// </summary>
//    public static Error Unexpected(string code, string? message = null) => new(code, ErrorType.Unexpected, message);

//    public static Error Failure(string code, string defaultMessage, Dictionary<string, object>? parameters = null) => new(code, ErrorType.Failure, defaultMessage, parameters);

//    public static Error External(string code, string? message = null) => new(code, ErrorType.External, message);

//    public static Error Timeout(string code, string? message = null) => new(code, ErrorType.Timeout, message);

//    /// <summary>
//    /// خطای None برای مواردی که Result موفق است.
//    /// </summary>
//    public static readonly Error None = new("General.None", ErrorType.Failure, string.Empty);

//    /// <summary>خطای عمومی Null Value</summary>
//    public static readonly Error NullValue = new("General.NullValue", ErrorType.Failure, "Null value is not allowed.");


//    private static class EmptyDictionary
//    {
//        public static readonly IReadOnlyDictionary<string, object?> Instance =
//            new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>());
//    }

//    ///// <summary>
//    ///// دریافت پیام Localized با استفاده از IStringLocalizer
//    ///// </summary>
//    //public string GetLocalizedMessage(IStringLocalizer localizer)
//    //{
//    //    if (localizer == null)
//    //        return DefaultMessage;

//    //    var localized = localizer[Code];

//    //    // اگر ترجمه پیدا نشد، پیام پیش‌فرض برگردانده می‌شود
//    //    if (localized.ResourceNotFound)
//    //        return DefaultMessage;

//    //    // جایگزینی پارامترها در پیام Localized
//    //    if (Parameters != null && Parameters.Any())
//    //    {
//    //        return Parameters.Aggregate(localized.Value,
//    //            (current, param) => current.Replace($"{{{param.Key}}}", param.Value?.ToString()));
//    //    }

//    //    return localized.Value;
//    //}



//    ///// <summary>
//    ///// دریافت پیام Localized با استفاده از IStringLocalizer<T>
//    ///// </summary>
//    //public string GetLocalizedMessage<T>(IStringLocalizer<T> localizer)
//    //{
//    //    if (localizer == null)
//    //        return DefaultMessage;

//    //    var localized = localizer[Code];

//    //    if (localized.ResourceNotFound)
//    //        return DefaultMessage;

//    //    if (Parameters != null && Parameters.Any())
//    //    {
//    //        var message = localized.Value;
//    //        foreach (var param in Parameters)
//    //        {
//    //            message = message.Replace($"{{{param.Key}}}", param.Value?.ToString() ?? string.Empty);
//    //        }
//    //        return message;
//    //    }

//    //    return localized.Value;
//    //}


//    ///// <summary>
//    ///// مقایسه دو Error بر اساس Code
//    ///// </summary>
//    //public bool Equals(Error? other)
//    //{
//    //    if (other is null) return false;
//    //    if (ReferenceEquals(this, other)) return true;
//    //    return Code == other.Code && Type == other.Type;
//    //}


//    //public override int GetHashCode() => HashCode.Combine(Code, Type);


//    ///// <inheritdoc/>
//    //public override string ToString() => $"[{Type}] {Code}: {DefaultMessage}";

//}

