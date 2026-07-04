using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{

    /// <summary>
    /// خطای تأیید نشدن ایمیل
    /// </summary>
    public sealed class EmailNotConfirmedException : DomainException
    {
        //public EmailNotConfirmedException()
        //    : base("Email address is not confirmed.", "EMAIL_NOT_CONFIRMED")
        //{
        //}

        //public EmailNotConfirmedException(Email email)
        //    : base($"Email address '{email}' is not confirmed.", "EMAIL_NOT_CONFIRMED")
        //{
        //    Parameters.Add("Email", email.Value);
        //}
        public EmailNotConfirmedException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
