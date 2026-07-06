using MyERP.BuildingBlocks.Application.Errors;

namespace MyERP.BuildingBlocks.Application.Results
{

    /// <summary>
    /// Result Pattern — نتیجه‌ی یک عملیات بدون مقدار برگشتی.
    /// به‌جای throw کردن Exception برای خطاهای کسب‌وکار،
    /// متدها یک Result برمی‌گردانند که یا موفق است یا حاوی خطا.
    /// این رویکرد کد را صریح‌تر، قابل‌پیش‌بینی‌تر و تست‌پذیرتر می‌کند.
    /// </summary>
    public class Result
    {
        /// <summary>
        /// آیا عملیات موفق بوده است؟
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// آیا عملیات با شکست مواجه شده است؟
        /// </summary>
        public bool IsFailure => !IsSuccess;

        /// <summary>
        /// خطای مرتبط با شکست عملیات.
        /// اگر IsSuccess برابر true باشد، این مقدار Error.None است.
        /// </summary>
        public AppError Error { get; }

        /// <summary>
        /// سازنده‌ی protected برای استفاده توسط کلاس‌های مشتق.
        /// </summary>
        protected Result(bool isSuccess, AppError error)
        {
            if (isSuccess && error != AppError.None)
                throw new InvalidOperationException("Success result cannot have an error");

            if (!isSuccess && error == AppError.None)
                throw new InvalidOperationException("Failure result must have an error");

            IsSuccess = isSuccess;
            Error = error;
        }

        #region Factory Methods

        /// <summary>
        /// ساخت یک Result موفق.
        /// </summary>
        public static Result Success() => new(true, AppError.None);

        /// <summary>
        /// ساخت یک Result ناموفق با خطای مشخص.
        /// </summary>
        public static Result Failure(AppError error) => new(false, error);

        /// <summary>
        /// ساخت یک Result موفق با مقدار برگشتی.
        /// </summary>
        public static Result<TValue> Success<TValue>(TValue value) =>
            Result<TValue>.Success(value);

        /// <summary>
        /// ساخت یک Result ناموفق با مقدار برگشتی.
        /// </summary>
        public static Result<TValue> Failure<TValue>(AppError error) =>
            Result<TValue>.Failure(error);

        #endregion
    }

    /// <summary>
    /// Result Pattern با مقدار برگشتی.
    /// وقتی عملیات موفق است، Value حاوی نتیجه است.
    /// وقتی عملیات ناموفق است، Error حاوی دلیل شکست است.
    /// </summary>
    /// <typeparam name="TValue">نوع مقدار برگشتی در صورت موفقیت</typeparam>
    public sealed class Result<TValue> : Result
    {
        private readonly TValue? _value;

        /// <summary>
        /// مقدار برگشتی عملیات.
        /// فقط در صورتی که IsSuccess برابر true باشد قابل دسترسی است.
        /// در غیر این صورت InvalidOperationException پرتاب می‌شود.
        /// </summary>
        public TValue Value => IsSuccess ? _value! : throw new InvalidOperationException("Cannot access value of failed result.");

        /// <summary>
        /// سازنده‌ی private — از طریق factory methods ساخته می‌شود.
        /// </summary>
        private Result(TValue? value, bool isSuccess, AppError error) : base(isSuccess, error)
        {
            _value = value;
        }

        #region Factory Methods

        /// <summary>
        /// ساخت یک Result موفق با مقدار.
        /// </summary>
        public static Result<TValue> Success(TValue value) =>
            new(value, true, AppError.None);

        /// <summary>
        /// ساخت یک Result ناموفق با خطای مشخص.
        /// </summary>
        public static Result<TValue> Failure(AppError error) =>
            new(default, false, error);

        #endregion

        #region Implicit Operators

        /// <summary>
        /// تبدیل ضمنی از TValue به Result موفق.
        /// این امکان را می‌دهد که مستقیماً مقدار برگردانده شود و
        /// کامپایلر آن را به Result تبدیل کند.
        /// </summary>
        public static implicit operator Result<TValue>(TValue value) =>
            Success(value);

        /// <summary>
        /// تبدیل ضمنی از Error به Result ناموفق.
        /// </summary>
        public static implicit operator Result<TValue>(AppError error) =>
            Failure(error);

        #endregion
    }

}
