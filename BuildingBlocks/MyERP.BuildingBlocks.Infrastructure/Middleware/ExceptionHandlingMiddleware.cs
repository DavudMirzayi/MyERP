using Microsoft.AspNetCore.Hosting;            // IWebHostEnvironment
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Resources;
using MyERP.BuildingBlocks.Domain.Exceptions;
using System.Net;
// رفع ابهام ApplicationException با alias
using AppException = MyERP.BuildingBlocks.Application.Exceptions.ApplicationLayerException;
using FluentValidationException = FluentValidation.ValidationException;
// رفع ابهام ApplicationException


namespace MyERP.BuildingBlocks.Infrastructure.Middleware
{


    /// <summary>
    /// Middleware سراسری برای مدیریت یکپارچه خطاها.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ExceptionHandlingMiddleware(
            RequestDelegate next,
            ILogger<ExceptionHandlingMiddleware> logger,
            IWebHostEnvironment environment,
            IStringLocalizer<SharedResource> localizer)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
            _localizer = localizer;
        }

        //public async Task InvokeAsync(HttpContext context)
        //{
        //    try
        //    {
        //        await _next(context);
        //    }
        //    catch (Exception exception)
        //    {
        //        await HandleExceptionAsync(context, exception);
        //    }
        //}

        //private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        //{
        //    _logger.LogError(exception, "An unhandled exception occurred: {Message}", exception.Message);

        //    var problemDetails = CreateProblemDetails(context, exception);

        //    context.Response.ContentType = "application/problem+json";
        //    context.Response.StatusCode = problemDetails.Status ?? (int)HttpStatusCode.InternalServerError;

        //    // WriteAsJsonAsync از Microsoft.AspNetCore.Http
        //    await context.Response.WriteAsJsonAsync(problemDetails);
        //}

        //private ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
        //{
        //    return exception switch
        //    {
        //        DomainException domainEx => CreateFromDomainException(context, domainEx),
        //        FluentValidationException fluentEx => CreateFromFluentValidation(context, fluentEx),
        //        AppException appEx => CreateFromApplicationException(context, appEx),
        //        _ => CreateUnknownException(context, exception)
        //    };
        //}

        //private ProblemDetails CreateFromDomainException(HttpContext context, DomainException exception)
        //{
        //    var statusCode = MapErrorTypeToHttpStatus(exception.ErrorType);
        //    var detail = GetLocalizedMessage(exception.ErrorCode, exception.Parameters);

        //    var problem = new ProblemDetails
        //    {
        //        Type = $"https://errors.yourapi.com/{exception.ErrorCode}",
        //        Title = "Business Rule Error",
        //        Status = statusCode,
        //        Detail = detail,
        //        Instance = context.Request.Path
        //    };

        //    // افزودن errorCode به Extensions
        //    problem.Extensions["errorCode"] = exception.ErrorCode;
        //    return problem;
        //}

        private ProblemDetails CreateFromFluentValidation(HttpContext context, FluentValidationException exception)
        {
            var errors = exception.Errors
                .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                .ToDictionary(g => g.Key, g => g.ToArray());

            // سازگار با تمام نسخه‌ها
            var problem = new ValidationProblemDetails
            {
                Detail = "One or more validation errors occurred.",
                Instance = context.Request.Path
            };
            foreach (var error in errors)
            {
                problem.Errors[error.Key] = error.Value;
            }

            problem.Type = "https://errors.yourapi.com/validation-error";
            problem.Title = "Validation Failed";
            problem.Status = (int)HttpStatusCode.BadRequest;

            return problem;
        }

        private ProblemDetails CreateFromApplicationException(HttpContext context, AppException exception)
        {
            var statusCode = exception.Code switch
            {
                "UNAUTHORIZED_OPERATION" => (int)HttpStatusCode.Forbidden,
                "INFRASTRUCTURE_ERROR" => (int)HttpStatusCode.InternalServerError,
                "CONFIGURATION_ERROR" => (int)HttpStatusCode.InternalServerError,
                _ => (int)HttpStatusCode.InternalServerError
            };

            var problem = new ProblemDetails
            {
                Type = $"https://errors.yourapi.com/{exception.Code}",
                Title = "Application Error",
                Status = statusCode,
                Detail = exception.Message,
                Instance = context.Request.Path
            };
            problem.Extensions["errorCode"] = exception.Code;
            return problem;
        }

        private ProblemDetails CreateUnknownException(HttpContext context, Exception exception)
        {
            return new ProblemDetails
            {
                Title = "Internal Server Error",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = _environment.IsDevelopment() ? exception.ToString() : "An unexpected error occurred.",
                Instance = context.Request.Path
            };
        }

        private static int MapErrorTypeToHttpStatus(ErrorType errorType) => errorType switch
        {
            ErrorType.Validation => (int)HttpStatusCode.BadRequest,
            ErrorType.NotFound => (int)HttpStatusCode.NotFound,
            ErrorType.Conflict => (int)HttpStatusCode.Conflict,
            ErrorType.Forbidden => (int)HttpStatusCode.Forbidden,
            ErrorType.Unauthorized => (int)HttpStatusCode.Unauthorized,
            ErrorType.BusinessRule => (int)HttpStatusCode.UnprocessableEntity,
            ErrorType.Unexpected => (int)HttpStatusCode.InternalServerError,
            _ => (int)HttpStatusCode.InternalServerError
        };

        private string GetLocalizedMessage(string errorCode, Dictionary<string, object>? parameters)
        {
            var localized = _localizer[errorCode];
            if (localized.ResourceNotFound)
                return errorCode; // fallback

            if (parameters == null || parameters.Count == 0)
                return localized.Value;

            var message = localized.Value;
            foreach (var param in parameters)
            {
                message = message.Replace($"{{{param.Key}}}", param.Value?.ToString() ?? string.Empty);
            }
            return message;
        }
    }
}