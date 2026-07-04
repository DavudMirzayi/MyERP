using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.DeleteRole
{
    public sealed record DeleteRoleCommand(Guid RoleId) : IRequest<Result>;
}
