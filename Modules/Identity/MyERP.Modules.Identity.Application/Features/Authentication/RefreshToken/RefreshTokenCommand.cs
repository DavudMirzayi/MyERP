using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken
{
    public sealed record RefreshTokenCommand(string RefreshToken, string? DeviceId, string? IpAddress, string? UserAgent) : IRequest<Result<RefreshTokenCommandResponse>>;

}
