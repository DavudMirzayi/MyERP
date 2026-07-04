namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Represents a single validation failure in a code-based and localization-ready format.
    /// </summary>
    public sealed record ValidationError
    {
        /// <summary>
        /// Name of the invalid property.
        /// Example: Email, Password, NationalCode
        /// </summary>
        public string PropertyName { get; }

        /// <summary>
        /// Stable language-neutral validation error code.
        /// Example: Validation.Email.Required
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Optional fallback message when localization is not available.
        /// </summary>
        public string? DefaultMessage { get; }

        /// <summary>
        /// Attempted value that caused validation failure.
        /// Should not contain sensitive values such as passwords.
        /// </summary>
        public object? AttemptedValue { get; }

        /// <summary>
        /// Parameters used to format the localized validation message.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Parameters { get; }

        public ValidationError(
            string propertyName,
            string code,
            string? defaultMessage = null,
            object? attemptedValue = null,
            IReadOnlyDictionary<string, object?>? parameters = null)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
                throw new ArgumentException("Property name cannot be null or empty.", nameof(propertyName));

            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Validation error code cannot be null or empty.", nameof(code));

            PropertyName = propertyName;
            Code = code;
            DefaultMessage = defaultMessage;
            AttemptedValue = attemptedValue;
            Parameters = parameters ?? new Dictionary<string, object?>();
        }
    }

}
