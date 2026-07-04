namespace MyERP.Modules.Identity.Application.Features.Roles.GetRoles
{
    public sealed record RoleResponse(
        Guid Id,
        string Name,
        string? Description,
        IReadOnlyCollection<string> Permissions);
}
