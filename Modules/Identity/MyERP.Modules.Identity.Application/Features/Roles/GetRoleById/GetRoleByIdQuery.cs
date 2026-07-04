using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Features.Roles.GetRoles;

namespace MyERP.Modules.Identity.Application.Features.Roles.GetRoleById
{
    public sealed record GetRoleByIdQuery(Guid RoleId) : IRequest<Result<RoleResponse>>;
}
