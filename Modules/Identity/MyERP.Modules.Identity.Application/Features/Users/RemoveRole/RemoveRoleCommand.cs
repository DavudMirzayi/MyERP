using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.RemoveRole
{
    public sealed record RemoveRoleCommand(Guid UserId, string RoleName) : IRequest<Result>;

}
