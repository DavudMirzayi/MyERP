using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{
    /// <summary>
    /// خطای اعتبارسنجی نامعتبر
    /// </summary>
    public sealed class InvalidCredentialsException : DomainException
    {
        //public InvalidCredentialsException()
        //    : base("Invalid email or password.", "INVALID_CREDENTIALS")
        //{
        //}

        //public InvalidCredentialsException(string message)
        //    : base(message, "INVALID_CREDENTIALS")
        //{
        //}
        public InvalidCredentialsException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
