namespace MyERP.Modules.Identity.Application.Features.Roles.GetRolePermissions
{
    public sealed record PermissionResponse(
        string Group,
        string Resource,
        string Action,
        string FullName);
}
