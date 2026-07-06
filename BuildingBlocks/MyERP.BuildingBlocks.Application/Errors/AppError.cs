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
        public ErrorType ErrorType { get; }

        public AppError[]? ValidationErrors { get; init; }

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
            ErrorType = type;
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

        /// <summary>
        /// Creates a validation error.
        /// Usually used for request validation failures.
        /// </summary>
        public static AppError Validation(string code, string? defaultMessage = null, IReadOnlyDictionary<string, object?>? parameters = null, IReadOnlyDictionary<string, object?>? metadata = null)
            => new(code, ErrorType.Validation, defaultMessage, parameters, metadata);

        public static AppError Validation(string code, string description)
            => new(code, ErrorType.Validation, description);

        public static AppError ValidationError(AppError[] errors)
            => new("Validation.Failed", ErrorType.Validation, "One or more validation errors occurred") { ValidationErrors = errors };

        public static AppError ValidationError(string propertyName, string errorMessage)
            => new($"Validation.{propertyName}", ErrorType.Validation, errorMessage);


        public static class EmptyDictionary
        {
            internal static readonly IReadOnlyDictionary<string, object?> Instance = new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>());
        }

    }

}
