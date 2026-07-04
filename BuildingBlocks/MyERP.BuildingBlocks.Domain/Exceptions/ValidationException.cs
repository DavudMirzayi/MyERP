namespace MyERP.BuildingBlocks.Domain.Exceptions
{
    /// <summary>
    /// خطای اعتبارسنجی Domain
    /// </summary>
    public class ValidationException : DomainException
    {
        //public ValidationException(string message, string errorCode = "VALIDATION_ERROR")
        //    : base(
        //        message: message,
        //        errorCode: errorCode,
        //        errorType: ErrorType.Validation)
        //{
        //}
        public ValidationException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
