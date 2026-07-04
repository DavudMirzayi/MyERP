using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Roles.GetRoles;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRoleById
{
    internal sealed class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, Result<RoleResponse>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRoleByIdQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<RoleResponse>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {
            var role = await _roleRepository.GetByIdAsync(RoleId.Create(request.RoleId), cancellationToken);

            if (role is null)
                return Result.Failure<RoleResponse>(IdentityErrors.Role.NotFound(request.RoleId));

            var response = new RoleResponse(
                role.Id.Value,
                role.Name,
                role.Description,
                role.Permissions.Select(p => p.FullName).ToList());

            return Result.Success(response);
        }
    }
}
