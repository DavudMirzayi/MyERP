using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای تکراری بودن شماره تلفن
    /// </summary>
    public sealed class PhoneAlreadyExistsException : DomainException
    {
        //public PhoneAlreadyExistsException(PhoneNumber phoneNumber)
        //    : base($"Phone number '{phoneNumber}' is already registered.", "PHONE_ALREADY_EXISTS")
        //{
        //    Parameters.Add("PhoneNumber", phoneNumber.Value);
        //}
        public PhoneAlreadyExistsException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
