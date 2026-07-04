using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.ActivateUser
{
    public sealed record ActivateUserCommand(Guid UserId) : IRequest<Result>;

}
