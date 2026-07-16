using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Infrastructure.Http;


namespace MyERP.BuildingBlocks.Infrastructure.ErrorHandling
{
    /// <summary>
    /// Extension methods for enriching RFC 7807 ProblemDetails responses.
    /// </summary>
    public static class ProblemDetailsExtensions
    {

        /// <summary>
        /// Adds the standard MyERP error contract fields to ProblemDetails.
        /// </summary>
        public static ProblemDetails WithError(this ProblemDetails problemDetails, LocalizedError error)
        {
            problemDetails.Extensions["errorCode"] = error.Code;
            problemDetails.Extensions["errorType"] = error.Type.ToString();
            problemDetails.Extensions["parameters"] = error.Parameters;
            problemDetails.Type = $"https://api.myerp.local/errors/{error.Code}";

            if (error.Parameters.Count > 0)
                problemDetails.Extensions["parameters"] = error.Parameters;

            if (error.Metadata.Count > 0)
                problemDetails.Extensions["metadata"] = error.Metadata;

            return problemDetails;
        }

        /// <summary>
        /// Adds trace and correlation identifiers to the response.
        /// These values are important for support, logs and distributed tracing.
        /// </summary>
        public static ProblemDetails WithTraceContext(this ProblemDetails problemDetails, HttpContext httpContext)
        {
            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;
            problemDetails.Extensions["timestamp"] = DateTime.UtcNow;

            var correlationId = httpContext.GetCorrelationId();

            if (!string.IsNullOrWhiteSpace(correlationId))
                problemDetails.Extensions["correlationId"] = correlationId;

            return problemDetails;
        }

        /// <summary>
        /// Adds the current request culture to the response.
        /// Useful for debugging localization issues.
        /// </summary>
        public static ProblemDetails WithCulture(this ProblemDetails problemDetails)
        {
            problemDetails.Extensions["culture"] = Thread.CurrentThread.CurrentUICulture.Name;

            return problemDetails;
        }
    }

}
