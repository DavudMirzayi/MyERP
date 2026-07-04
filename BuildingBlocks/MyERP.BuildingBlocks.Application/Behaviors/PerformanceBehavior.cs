using MediatR;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;

namespace MyERP.BuildingBlocks.Application.Behaviors
{

    /// <summary>
    /// MediatR Pipeline Behavior برای شناسایی عملیات کند.
    /// اگر زمان اجرا از آستانه‌ی تعریف‌شده بیشتر شود، Warning لاگ می‌شود.
    /// این اطلاعات توسط OpenTelemetry جمع‌آوری می‌شود.
    /// </summary>
    public sealed class PerformanceBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        // آستانه‌ی هشدار: عملیات‌هایی که بیش از ۵۰۰ms طول بکشند
        private const int WarningThresholdMs = 500;

        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
        private readonly ICurrentUser _currentUserService;

        public PerformanceBehavior(
            ILogger<PerformanceBehavior<TRequest, TResponse>> logger,
            ICurrentUser currentUserService)
        {
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            var response = await next();

            stopwatch.Stop();

            if (stopwatch.ElapsedMilliseconds > WarningThresholdMs)
            {
                _logger.LogWarning(
                    "عملیات کند شناسایی شد: {RequestName} توسط کاربر {UserId} در {ElapsedMs}ms اجرا شد. درخواست: {@Request}",
                    typeof(TRequest).Name,
                    _currentUserService.UserId,
                    stopwatch.ElapsedMilliseconds,
                    request);
            }

            return response;
        }
    }

}
