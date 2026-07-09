using FluentValidation;
using MediatR;
using MyERP.BuildingBlocks.Application.Errors;
using MyERP.BuildingBlocks.Application.Results;

/// <summary>
/// Pipeline Behavior برای اعتبارسنجی خودکار همه Request‌ها.
/// اگر Validator وجود داشته باشد، قبل از رسیدن به Handler اجرا می‌شود.
/// در صورت خطا، Result.Failure برگردانده می‌شود (بدون throw Exception).
/// </summary>
/// <typeparam name="TRequest">نوع درخواست ورودی</typeparam>
/// <typeparam name="TResponse">نوع پاسخ خروجی — باید از Resultارث برده باشد</typeparam>
namespace MyERP.BuildingBlocks.Application.Behaviors
{
    public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f is not null).ToList();

            if (failures.Count == 0)
                return await next();

            // ساخت خطاهای اعتبارسنجی
            var validationErrors = failures.Select(f => AppError.ValidationError(f.PropertyName, f.ErrorMessage)).ToArray();

            var combinedError = AppError.ValidationError(validationErrors);

            // بررسی نوع پاسخ (Result یا Result<T>)
            if (typeof(TResponse) == typeof(Result))
            {
                return (TResponse)(object)Result.Failure(combinedError);
            }

            // پشتیبانی از Result<T>
            var responseType = typeof(TResponse);
            if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var failureMethod = responseType.GetMethod("Failure", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                if (failureMethod is not null)
                {
                    var failureResult = failureMethod.Invoke(null, new object[] { combinedError });
                    return (TResponse)failureResult!;
                }
            }

            throw new InvalidOperationException($"ValidationBehavior does not support response type '{typeof(TResponse).Name}'. " + "Only Result and Result<T> are supported.");
        }
    }


    //public sealed class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse> where TResponse : Result
    //{
    //    private readonly IEnumerable<IValidator<TRequest>> _validators;

    //    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    //    {
    //        _validators = validators;
    //    }

    //    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    //    {
    //        // اگر Validator ثبت نشده باشد، مستقیم به Handler می‌رود
    //        if (!_validators.Any())
    //            return await next();

    //        // اجرای همه Validatorها به‌صورت موازی
    //        var context = new ValidationContext<TRequest>(request);
    //        var validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(context, cancellationToken)));

    //        // جمع‌آوری خطاها
    //        var failures = validationResults
    //            .SelectMany(r => r.Errors)
    //            .Where(f => f is not null)
    //            .ToList();

    //        if (failures.Count == 0)
    //            return await next();

    //        // ساخت آرایه‌ای از AppError برای هر خطای اعتبارسنجی
    //        var errors = failures.Select(f => AppError.ValidationError(f.PropertyName, f.ErrorMessage)).ToArray();

    //        // ساخت یک AppError ترکیبی از همه خطاها
    //        var combinedError = AppError.ValidationError(errors);

    //        // برگرداندن Result.Failure بدون throw
    //        return (TResponse)(Result)Result.Failure(combinedError);
    //    }
    //}

}
