using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.Modules.Identity.Application.Features.Roles.RemovePermission
{
    public record RemovePermissionCommand(Guid RoleId, string Group, string Resource, string Action) : ICommand;

}
