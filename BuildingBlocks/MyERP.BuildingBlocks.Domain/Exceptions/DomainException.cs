using System.Collections.ObjectModel;

namespace MyERP.BuildingBlocks.Domain.Exceptions
{

    /// <summary>
    /// پایه‌ترین Exception برای خطاهای Domain
    /// </summary>
    public abstract class DomainException : Exception
    {
        /// <summary>
        /// Unique error code representing this domain exception.
        /// </summary>
        public string Code { get; }


        /// <summary>
        /// Optional parameters related to the error.
        /// </summary>
        public IReadOnlyDictionary<string, object?> Parameters { get; }

        protected DomainException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code)
        {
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














