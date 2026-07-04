using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.DeleteUser
{
    public sealed record DeleteUserCommand(Guid UserId) : IRequest<Result>;

}
