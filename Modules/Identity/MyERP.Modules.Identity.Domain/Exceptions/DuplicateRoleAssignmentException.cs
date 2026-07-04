using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Application.Exceptions
{
    /// <summary>
    /// خطای اضافه کردن نقش تکراری
    /// </summary>
    public sealed class DuplicateRoleAssignmentException : DomainException
    {
        //public DuplicateRoleAssignmentException(RoleId roleId)
        //    : base($"User already has role with ID '{roleId}'.", "DUPLICATE_ROLE_ASSIGNMENT")
        //{
        //    Parameters.Add("RoleId", roleId.Value);
        //}
        public DuplicateRoleAssignmentException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
