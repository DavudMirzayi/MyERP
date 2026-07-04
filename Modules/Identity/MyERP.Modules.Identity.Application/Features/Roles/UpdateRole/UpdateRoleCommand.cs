using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.UpdateRole
{
    public sealed record UpdateRoleCommand(Guid RoleId, string Name, string? Description) : IRequest<Result>;
}
