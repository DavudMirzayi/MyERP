
using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای تعلیق کاربر
    /// </summary>
    public sealed class UserSuspendedException : DomainException
    {
        //public UserSuspendedException(UserId userId)
        //    : base($"User with ID '{userId}' is suspended.", "USER_SUSPENDED")
        //{
        //    Parameters.Add("UserId", userId.Value);
        //}
        public UserSuspendedException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
