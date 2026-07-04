using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRoles
{
    public record GetRolesQuery : IRequest<Result<IReadOnlyCollection<RoleResponse>>>;


}
