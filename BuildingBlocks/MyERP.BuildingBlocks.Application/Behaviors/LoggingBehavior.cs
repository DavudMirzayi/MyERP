using MediatR;
using Microsoft.Extensions.Logging;

namespace MyERP.BuildingBlocks.Application.Behaviors
{

    /// <summary>
    /// MediatR Pipeline Behavior برای لاگ‌گیری خودکار Command/Query ها.
    /// زمان اجرا و نتیجه‌ی هر Request را لاگ می‌کند.
    /// </summary>
    public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
        {
            _logger = logger;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            _logger.LogInformation("شروع پردازش {RequestName}", requestName);

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var response = await next();
                stopwatch.Stop();

                _logger.LogInformation(
                    "پایان پردازش {RequestName} در {ElapsedMs}ms",
                    requestName, stopwatch.ElapsedMilliseconds);

                return response;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex,
                    "خطا در پردازش {RequestName} پس از {ElapsedMs}ms",
                    requestName, stopwatch.ElapsedMilliseconds);
                throw;
            }
        }
    }

}
