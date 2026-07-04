using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{

    public sealed class UserNotFoundException : DomainException
    {
        //public UserNotFoundException(UserId userId)
        //    : base($"User with ID '{userId}' was not found.", "USER_NOT_FOUND")
        //{
        //    Parameters.Add("UserId", userId.Value);
        //}

        //public UserNotFoundException(Email email)
        //    : base($"User with email '{email}' was not found.", "USER_NOT_FOUND")
        //{
        //    Parameters.Add("Email", email.Value);
        //}
        public UserNotFoundException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
