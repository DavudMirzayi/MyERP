using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای غیرفعال بودن کاربر
    /// </summary>
    public sealed class UserInactiveException : DomainException
    {
        //public UserInactiveException(UserId userId)
        //    : base($"User with ID '{userId}' is inactive.", "USER_INACTIVE")
        //{
        //    Parameters.Add("UserId", userId.Value);
        //}
        public UserInactiveException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
