using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRolePermissions
{
    public class GetRolePermissionsQueryHandler : IRequestHandler<GetRolePermissionsQuery, Result<List<PermissionResponse>>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRolePermissionsQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<List<PermissionResponse>>> Handle(
            GetRolePermissionsQuery request,
            CancellationToken cancellationToken)
        {
            var roleId = RoleId.Create(request.RoleId);

            var role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);

            if (role is null)
                return Result.Failure<List<PermissionResponse>>(IdentityErrors.Role.NotFound(request.RoleId));

            var permissions = role.Permissions
                .Select(permission => new PermissionResponse(
                    permission.Group,
                    permission.Resource,
                    permission.Action,
                    permission.FullName))
                .ToList();

            return Result.Success(permissions);
        }
    }

}
