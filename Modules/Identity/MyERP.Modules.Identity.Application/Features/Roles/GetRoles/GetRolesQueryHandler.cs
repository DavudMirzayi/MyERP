

using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Domain.Repositories;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRoles
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQuery, Result<IReadOnlyCollection<RoleResponse>>>
    {
        private readonly IRoleRepository _roleRepository;

        public GetRolesQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<Result<IReadOnlyCollection<RoleResponse>>> Handle(
            GetRolesQuery request,
            CancellationToken cancellationToken)
        {
            var roles = await _roleRepository.GetAllAsync(cancellationToken);

            var response = roles
                .Select(role => new RoleResponse(
                    role.Id.Value,
                    role.Name,
                    role.Description,
                    role.Permissions.Select(permission => permission.FullName).ToList()))
                .ToList();

            return Result.Success<IReadOnlyCollection<RoleResponse>>(response);
        }
    }
}
