using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.AssignRole
{
    public sealed record AssignRoleCommand(UserId UserId, string RoleName) : IRequest<Result>;

}
