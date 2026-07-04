using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRolePermissions
{
    public record GetRolePermissionsQuery(Guid RoleId) : IRequest<Result<List<PermissionResponse>>>;


}
