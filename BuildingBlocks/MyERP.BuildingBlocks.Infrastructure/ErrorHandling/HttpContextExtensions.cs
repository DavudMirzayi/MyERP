using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Infrastructure.ErrorHandling
{

    /// <summary>
    /// HTTP context helper methods used by infrastructure-level components.
    /// </summary>
    public static class HttpContextExtensions
    {
        private const string CorrelationIdHeaderName = "X-Correlation-ID";

        /// <summary>
        /// Gets the correlation id from the request header.
        /// If the header does not exist, returns the ASP.NET Core trace identifier.
        /// </summary>
        public static string GetCorrelationId(this HttpContext httpContext)
        {
            if (httpContext.Request.Headers.TryGetValue(CorrelationIdHeaderName, out var correlationId) && !string.IsNullOrWhiteSpace(correlationId))
            {
                return correlationId.ToString();
            }

            return httpContext.TraceIdentifier;
        }
    }

}
