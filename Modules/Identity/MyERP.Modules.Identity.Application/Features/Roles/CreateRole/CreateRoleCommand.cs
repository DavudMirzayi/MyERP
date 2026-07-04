using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Roles.CreateRole
{
    public record CreateRoleCommand(string Name, string? Description) : IRequest<Result<Guid>>;

}
