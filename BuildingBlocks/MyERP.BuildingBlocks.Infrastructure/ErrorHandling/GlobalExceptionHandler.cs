using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Abstractions.Localization;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Exceptions;
using MyERP.BuildingBlocks.Domain.Exceptions;
using System.Globalization;


namespace MyERP.BuildingBlocks.Infrastructure.ErrorHandling
{

    /// <summary>
    /// Centralized exception handler that converts exceptions into standardized ProblemDetails responses.
    /// This is the last line of defense for unexpected exceptions and domain exceptions.
    /// </summary>
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IErrorLocalizer _localizer;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IErrorLocalizer localizer)
        {
            _logger = logger;
            _localizer = localizer;
        }

        /// <summary>
        /// Handles an exception and writes a standardized ProblemDetails response.
        /// </summary>
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var error = MapExceptionToError(exception);

            LogException(exception, error);

            var culture = CultureInfo.CurrentUICulture;
            var localizedError = _localizer.Localize(error, culture);

            var statusCode = MapErrorTypeToHttpStatusCode(error.ErrorType);

            var problemDetails = new ProblemDetails
            {
                Title = localizedError.Title,
                Detail = localizedError.Detail,
                Status = statusCode,
                Instance = httpContext.Request.Path
            };

            problemDetails
                .WithError(localizedError)
                .WithTraceContext(httpContext)
                .WithCulture();

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }

        /// <summary>
        /// Converts known exception types to application Error objects.
        /// Unknown exceptions are mapped to a generic unexpected error.
        /// </summary>
        private static AppError MapExceptionToError(Exception exception)
            => exception switch
            {
                ApplicationLayerException ex => AppError.Create(
                    code: ex.Code,
                    type: ErrorType.Failure, // یا هر Type که منطقی‌تر است
                    parameters: ex.Parameters),

                BusinessRuleValidationException ex => AppError.BusinessRule(
                    code: ex.Code,
                    parameters: ex.Parameters),

                DomainException ex => AppError.BusinessRule(
                    code: ex.Code,
                    parameters: ex.Parameters),

                OperationCanceledException => AppError.Timeout(
                    code: "System.OperationCanceled",
                    defaultMessage: "The operation was canceled or timed out."),

                TimeoutException => AppError.Timeout(
                    code: "System.Timeout",
                    defaultMessage: "The operation timed out."),

                UnauthorizedAccessException => AppError.Forbidden(
                    code: "System.Access.Forbidden",
                    defaultMessage: "Access to this resource is forbidden."),

                _ => AppError.UnexpectedSystemError
            };


        /// <summary>
        /// Maps internal error categories to HTTP status codes.
        /// </summary>
        private static int MapErrorTypeToHttpStatusCode(ErrorType type)
            => type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.BusinessRule => StatusCodes.Status422UnprocessableEntity,
                ErrorType.External => StatusCodes.Status503ServiceUnavailable,
                ErrorType.Timeout => StatusCodes.Status504GatewayTimeout,
                ErrorType.Unexpected => StatusCodes.Status500InternalServerError,
                ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
                _ => StatusCodes.Status500InternalServerError
            };

        /// <summary>
        /// Logs exceptions based on their severity.
        /// Expected domain errors are logged as warnings.
        /// Unexpected errors are logged as errors.
        /// </summary>
        private void LogException(Exception exception, AppError error)
        {
            if (error.ErrorType is ErrorType.BusinessRule or ErrorType.Validation or ErrorType.NotFound or ErrorType.Conflict)
            {
                _logger.LogWarning(
                    exception,
                    "Handled exception occurred. ErrorCode: {ErrorCode}, ErrorType: {ErrorType}",
                    error.Code,
                    error.ErrorType);

                return;
            }

            _logger.LogError(
                exception,
                "Unhandled exception occurred. ErrorCode: {ErrorCode}, ErrorType: {ErrorType}",
                error.Code,
                error.ErrorType);
        }
    }

}
