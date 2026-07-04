namespace MyERP.BuildingBlocks.Domain.Exceptions
{
    /// <summary>
    /// خطای عدم احراز هویت (Unauthorized)
    /// </summary>
    public class UnauthorizedException : DomainException
    {
        //public UnauthorizedException(string message = "Authentication is required to access this resource.")
        //    : base(
        //        message: message,
        //        errorCode: "UNAUTHORIZED",
        //        errorType: ErrorType.Unauthorized)
        //{
        //}
        public UnauthorizedException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
