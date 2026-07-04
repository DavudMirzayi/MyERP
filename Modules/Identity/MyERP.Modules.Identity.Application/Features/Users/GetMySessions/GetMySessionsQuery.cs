using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Users.GetMySessions
{
    public sealed record GetMySessionsQuery() : IRequest<Result<IReadOnlyCollection<MySessionResponse>>>;

}
