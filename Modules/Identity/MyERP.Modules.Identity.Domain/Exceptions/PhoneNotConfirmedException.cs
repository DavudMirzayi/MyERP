using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای تأیید نشدن شماره تلفن
    /// </summary>
    public sealed class PhoneNotConfirmedException : DomainException
    {
        //public PhoneNotConfirmedException()
        //    : base("Phone number is not confirmed.", "PHONE_NOT_CONFIRMED")
        //{
        //}

        //public PhoneNotConfirmedException(PhoneNumber phoneNumber)
        //    : base($"Phone number '{phoneNumber}' is not confirmed.", "PHONE_NOT_CONFIRMED")
        //{
        //    Parameters.Add("PhoneNumber", phoneNumber.Value);
        //}
        public PhoneNotConfirmedException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
