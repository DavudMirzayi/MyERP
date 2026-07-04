using System.Collections.ObjectModel;

namespace MyERP.BuildingBlocks.Application.Exceptions
{

    /// <summary>
    /// پایه‌ترین Exception برای خطاهای Application
    /// </summary>
    public abstract class ApplicationLayerException : Exception
    {
        /// <summary>
        /// Stable, language-neutral error code.
        /// Used for localization, logging and ProblemDetails responses.
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// Optional structured parameters used by localization and diagnostics.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Parameters { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationLayerException"/> class.
        /// </summary>
        protected ApplicationLayerException(string code, string? message = null, IReadOnlyDictionary<string, object?>? parameters = null, Exception? innerException = null)
            : base(message ?? code, innerException)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Error code cannot be null or empty.", nameof(code));

            Code = code;
            Parameters = parameters is null
                ? EmptyDictionary.Instance
                : new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>(parameters));
        }

        private static class EmptyDictionary
        {
            public static readonly IReadOnlyDictionary<string, object?> Instance =
                new ReadOnlyDictionary<string, object?>(new Dictionary<string, object?>());
        }

    }

}
