using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Authentication.LogoutAllSessions
{
    public sealed record LogoutAllSessionsCommand(string? DeviceId, string? IpAddress, string? UserAgent) : IRequest<Result>;

}
