using FluentValidation;
using MediatR;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Behaviors
{


    /// <summary>
    /// Pipeline Behavior برای اعتبارسنجی خودکار همه Request‌ها.
    /// اگر Validator وجود داشته باشد، قبل از رسیدن به Handler اجرا می‌شود.
    /// در صورت خطا، Result.Failure برگردانده می‌شود (بدون throw Exception).
    /// </summary>
    /// <typeparam name="TRequest">نوع درخواست ورودی</typeparam>
    /// <typeparam name="TResponse">نوع پاسخ خروجی — باید از Resultارث برده باشد</typeparam>
    public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse> where TResponse : Result
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            // اگر Validator ثبت نشده باشد، مستقیم به Handler می‌رود
            if (!_validators.Any())
                return await next();

            // اجرای همه Validatorها به‌صورت موازی
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // جمع‌آوری خطاها
            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .ToList();

            if (failures.Count == 0)
                return await next();

            // ساخت آرایه‌ای از AppError برای هر خطای اعتبارسنجی
            var errors = failures
                .Select(f => AppError.ValidationError(f.PropertyName, f.ErrorMessage))
                .ToArray();

            // ساخت یک AppError ترکیبی از همه خطاها
            var combinedError = AppError.ValidationError(errors);

            // برگرداندن Result.Failure بدون throw
            return (TResponse)(Result)Result.Failure(combinedError);
        }
    }
}
