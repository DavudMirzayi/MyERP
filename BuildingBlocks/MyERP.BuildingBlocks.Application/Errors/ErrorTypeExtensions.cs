using Microsoft.AspNetCore.Http;

namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Extensions for mapping error types.
    /// </summary>
    public static class ErrorTypeExtensions
    {
        public static int ToHttpStatusCode(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Failure => StatusCodes.Status400BadRequest,
                ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status500InternalServerError
            };
        }

        public static string ToProblemDetailsTitle(this ErrorType errorType)
        {
            return errorType switch
            {
                ErrorType.Validation => "Validation Error",
                ErrorType.NotFound => "Resource Not Found",
                ErrorType.Conflict => "Conflict",
                ErrorType.Unauthorized => "Unauthorized",
                ErrorType.Forbidden => "Forbidden",
                ErrorType.Failure => "Request Failed",
                ErrorType.Unexpected => "Unexpected Error",
                _ => "Error"
            };
        }
    }



    #region Minimal Api

    //public static class ResultExtensions
    //{
    //    public static IResult ToHttpResult(this Result result)
    //    {
    //        if (result.IsSuccess)
    //            return Results.NoContent();

    //        return result.Error!.ToProblemHttpResult();
    //    }

    //    public static IResult ToHttpResult<T>(this Result<T> result)
    //    {
    //        if (result.IsSuccess)
    //            return Results.Ok(result.Value);

    //        return result.Error!.ToProblemHttpResult();
    //    }

    //    public static IResult ToCreatedHttpResult<T>(
    //        this Result<T> result,
    //        string uri)
    //    {
    //        if (result.IsSuccess)
    //            return Results.Created(uri, result.Value);

    //        return result.Error!.ToProblemHttpResult();
    //    }

    //    private static IResult ToProblemHttpResult(this AppError error)
    //    {
    //        var statusCode = error.Type.ToHttpStatusCode();

    //        var problemDetails = new ProblemDetails
    //        {
    //            Status = statusCode,
    //            Title = error.Type.ToProblemDetailsTitle(),
    //            Detail = error.DefaultMessage,
    //            Type = $"https://httpstatuses.com/{statusCode}"
    //        };

    //        problemDetails.Extensions["code"] = error.Code;

    //        if (error.Parameters.Count > 0)
    //            problemDetails.Extensions["parameters"] = error.Parameters;

    //        return Results.Problem(problemDetails);
    //    }
    //}


    #endregion

}
