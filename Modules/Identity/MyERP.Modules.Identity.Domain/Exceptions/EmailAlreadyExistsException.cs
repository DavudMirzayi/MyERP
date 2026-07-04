using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{

    /// <summary>
    /// خطای تکراری بودن ایمیل
    /// </summary>
    public sealed class EmailAlreadyExistsException : DomainException
    {
        //public EmailAlreadyExistsException(Email email)
        //    : base($"Email '{email}' is already registered.", "EMAIL_ALREADY_EXISTS")
        //{
        //    Parameters.Add("Email", email.Value);
        //}
        public EmailAlreadyExistsException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }

}
