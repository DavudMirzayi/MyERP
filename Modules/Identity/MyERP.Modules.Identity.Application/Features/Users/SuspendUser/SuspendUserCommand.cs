using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.SuspendUser
{
    public sealed record SuspendUserCommand(Guid UserId, string Reason) : IRequest<Result>;

}
