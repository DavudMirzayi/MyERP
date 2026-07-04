using MediatR;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Logout
{
    public sealed record LogoutCommand(
        string? RefreshToken,
        string? SessionId,
        string? DeviceId,
        string? IpAddress,
        string? UserAgent) : IRequest<Result>;
}

//دو حالت logout را پشتیبانی می‌کنیم:

//logout با RefreshToken
//logout با SessionId