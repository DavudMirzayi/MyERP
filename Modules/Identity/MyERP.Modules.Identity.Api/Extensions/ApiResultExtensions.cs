using Microsoft.AspNetCore.Http;
using MyERP.BuildingBlocks.Application.Errors;

namespace MyERP.Modules.Identity.Api.Extensions
{
    public static class ApiResultExtensions
    {
        public static IResult ToHttpResult(this AppError error)
        {
            var statusCode = error.ErrorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };

            return Results.Problem(
                detail: error.DefaultMessage,
                statusCode: statusCode,
                title: "Error",
                extensions: new Dictionary<string, object?>
                {
                { "code", error.Code },
                { "parameters", error.Parameters }
                });
        }
    }
}
