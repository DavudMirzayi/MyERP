using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.Modules.Identity.Api.Extensions;
using MyERP.Modules.Identity.Application.Features.Users.ChangePassword;
namespace MyERP.Modules.Identity.Api.Features.Users.ChangePassword
{
    internal static class ChangePasswordEndpoint
    {
        public static async Task<IResult> HandleAsync([FromBody] ChangePasswordRequest request, ISender sender, CancellationToken ct)
        {
            var command = new ChangePasswordCommand(request.CurrentPassword, request.NewPassword, request.ConfirmPassword);

            var result = await sender.Send(command, ct);

            // استفاده از Match برای تبدیل نتیجه لایه Application به خروجی HTTP
            return result.Match(onSuccess: () => Results.NoContent(), onFailure: error => error.ToHttpResult());

        }
    }

}
