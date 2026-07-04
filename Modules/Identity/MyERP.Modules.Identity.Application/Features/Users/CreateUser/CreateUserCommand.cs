using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.CreateUser
{
    public sealed record CreateUserCommand(
        string UserName,
        string Email,
        string FirstName,
        string LastName,
        string Password,
        string? PhoneNumber = null) : IRequest<Result<Guid>>;
}
