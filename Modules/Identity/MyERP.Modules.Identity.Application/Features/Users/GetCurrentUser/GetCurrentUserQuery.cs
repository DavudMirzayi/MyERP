using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.GetCurrentUser
{
    public sealed record GetCurrentUserQuery() : IRequest<Result<CurrentUserResponse>>;

}
