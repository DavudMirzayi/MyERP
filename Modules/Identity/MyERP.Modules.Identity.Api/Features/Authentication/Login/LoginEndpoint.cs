using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.Modules.Identity.Api.Extensions;
using MyERP.Modules.Identity.Application.Features.Authentication.Login;

namespace MyERP.Modules.Identity.Api.Features.Authentication.Login
{
    internal static class LoginEndpoint
    {
        public static async Task<IResult> HandleAsync([FromBody] LoginRequest request, [FromHeader(Name = "User-Agent")] string? userAgent, HttpContext context,
            ISender sender, CancellationToken ct)
        {
            var command = new LoginUserCommand(request.Identifier, request.Password, request.DeviceId, context.Connection.RemoteIpAddress?.ToString(), userAgent);

            var result = await sender.Send(command, ct);


            return result.Match(response => Results.Ok(new LoginResponse(response.UserId, response.AccessToken, response.RefreshToken,
                    response.AccessTokenExpiresAtUtc.UtcDateTime, response.RefreshTokenExpiresAtUtc.UtcDateTime, response.RequiresMfa)), error => error.ToHttpResult()); // این متد را در BuildingBlocks داریم
        }
    }
}
