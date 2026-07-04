using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Abstractions.Authentication
{
    public interface IUserPermissionReader
    {
        Task<IReadOnlyCollection<string>> GetRoleNamesAsync(IReadOnlyCollection<RoleId> roleIds, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<string>> GetPermissionsAsync(IReadOnlyCollection<RoleId> roleIds, CancellationToken cancellationToken = default);
    }
}
