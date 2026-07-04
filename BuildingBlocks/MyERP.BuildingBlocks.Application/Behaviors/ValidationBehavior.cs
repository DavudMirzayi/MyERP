using FluentValidation;
using MediatR;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Behaviors
{

    /// <summary>
    /// MediatR Pipeline Behavior برای اعتبارسنجی خودکار Command/Query ها.
    /// قبل از رسیدن به Handler، تمام Validator های مرتبط اجرا می‌شوند.
    /// اگر اعتبارسنجی شکست بخورد، Handler اصلاً فراخوانی نمی‌شود.
    /// </summary>
    public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            var failures = (await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken))))
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            if (failures.Count == 0)
                return await next();

            // تبدیل خطاهای FluentValidation به Result Failure
            var errors = failures
                .Select(f => AppError.Validation(f.PropertyName, f.ErrorMessage))
                .ToList();

            // اگر TResponse از نوع Result باشد، خطا را به‌صورت Result برمی‌گردانیم
            if (typeof(TResponse) == typeof(Result))
                return (TResponse)(object)Result.Failure(errors[0]);

            // برای Result<T>
            var resultType = typeof(TResponse).GetGenericArguments()[0];
            var failureMethod = typeof(Result)
                .GetMethod(nameof(Result.Failure), 1, [typeof(AppError)])!
                .MakeGenericMethod(resultType);

            return (TResponse)failureMethod.Invoke(null, [errors[0]])!;
        }
    }


}
