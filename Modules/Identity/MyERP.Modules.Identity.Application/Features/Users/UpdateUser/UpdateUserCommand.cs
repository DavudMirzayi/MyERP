using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.UpdateUser
{
    public sealed record UpdateUserCommand(Guid UserId, string UserName, string Email, FullName userFullName) : IRequest<Result>;
}
