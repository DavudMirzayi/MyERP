using MyERP.BuildingBlocks.Application.Results;

namespace MyERP.BuildingBlocks.Application.Errors
{

    /// <summary>
    /// Extension method های کاربردی برای Result Pattern.
    /// این متدها کار با Result را functional-style می‌کنند
    /// و از تو-در-تو شدن if/else جلوگیری می‌کنند.
    /// </summary>
    public static class ResultExtensions
    {
        /// <summary>
        /// اگر Result موفق بود، تابع mapper را روی Value اجرا کن و Result جدید برگردان.
        /// اگر ناموفق بود، همان خطا را منتقل کن.
        /// مثال: result.Map(user => user.Name)
        /// </summary>
        public static Result<TOut> Map<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> mapper)
        {
            return result.IsSuccess ? Result.Success(mapper(result.Value)) : Result.Failure<TOut>(result.Error);
        }

        /// <summary>
        /// اگر Result موفق بود، تابع async mapper را اجرا کن.
        /// نسخه‌ی async از Map برای عملیات‌های async.
        /// </summary>
        public static async Task<Result<TOut>> MapAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<TOut>> mapper)
        {
            return result.IsSuccess ? Result.Success(await mapper(result.Value)) : Result.Failure<TOut>(result.Error);
        }


        /// <summary>
        /// اگر Result موفق بود، تابع binder را اجرا کن که خودش یک Result برمی‌گرداند.
        /// برای زنجیر کردن عملیاتی که هر کدام ممکن است شکست بخورند مناسب است.
        /// مثال: result.Bind(user => GetUserOrders(user.Id))
        /// </summary>
        public static Result<TOut> Bind<TIn, TOut>(this Result<TIn> result, Func<TIn, Result<TOut>> binder)
        {
            return result.IsSuccess ? binder(result.Value) : Result.Failure<TOut>(result.Error);
        }

        /// <summary>
        /// نسخه‌ی async از Bind.
        /// </summary>
        public static async Task<Result<TOut>> BindAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> binder)
        {
            return result.IsSuccess ? await binder(result.Value) : Result.Failure<TOut>(result.Error);
        }


        /// <summary>
        /// بر اساس موفق یا ناموفق بودن Result، یکی از دو تابع را اجرا کن.
        /// برای تبدیل Result به نوع دیگر (مثلاً ActionResult در Controller) مناسب است.
        /// </summary>
        public static TOut Match<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> onSuccess, Func<AppError, TOut> onFailure)
        {
            return result.IsSuccess ? onSuccess(result.Value) : onFailure(result.Error);
        }

        public static TOut Match<TOut>(this Result result, Func<TOut> onSuccess, Func<AppError, TOut> onFailure)
        {
            return result.IsSuccess ? onSuccess() : onFailure(result.Error);
        }

        /// <summary>
        /// نسخه‌ی async از Match.
        /// </summary>
        public static async Task<TOut> MatchAsync<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<TOut>> onSuccess, Func<AppError, Task<TOut>> onFailure)
        {
            return result.IsSuccess ? await onSuccess(result.Value) : await onFailure(result.Error);
        }


        /// <summary>
        /// اگر Result موفق بود، action را اجرا کن (بدون تغییر Result).
        /// برای side-effect هایی مثل لاگ کردن مناسب است.
        /// </summary>
        public static Result<TValue> OnSuccess<TValue>(this Result<TValue> result, Action<TValue> action)
        {
            if (result.IsSuccess)
                action(result.Value);

            return result;
        }

        /// <summary>
        /// اگر Result ناموفق بود، action را اجرا کن (بدون تغییر Result).
        /// برای لاگ کردن خطا یا اطلاع‌رسانی مناسب است.
        /// </summary>
        public static Result<TValue> OnFailure<TValue>(this Result<TValue> result, Action<AppError> action)
        {
            if (result.IsFailure)
                action(result.Error);

            return result;
        }

    }

}


