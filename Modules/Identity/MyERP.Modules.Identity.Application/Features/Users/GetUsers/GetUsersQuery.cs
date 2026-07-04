using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUsers
{
    public sealed record GetUsersQuery() : IRequest<Result<IReadOnlyCollection<UserListItem>>>;

}
