using MyERP.BuildingBlocks.Domain.Exceptions;

namespace MyERP.Modules.Identity.Domain.Exceptions
{
    /// <summary>
    /// خطای پیدا نشدن نقش
    /// </summary>
    public sealed class RoleNotFoundException : DomainException
    {
        //public RoleNotFoundException(RoleId roleId)
        //    : base($"Role with ID '{roleId}' was not found.", "ROLE_NOT_FOUND")
        //{
        //    Parameters.Add("RoleId", roleId.Value);
        //}

        //public RoleNotFoundException(string roleName)
        //    : base($"Role with name '{roleName}' was not found.", "ROLE_NOT_FOUND")
        //{
        //    Parameters.Add("RoleName", roleName);
        //}
        public RoleNotFoundException(string code, IReadOnlyDictionary<string, object?>? parameters = null) : base(code, parameters)
        {
        }
    }
}
