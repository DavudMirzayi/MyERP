using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.AddPermission
{
    public record AddPermissionCommand(Guid RoleId, string Group, string Resource, string Action) : IRequest<Result>;

}
