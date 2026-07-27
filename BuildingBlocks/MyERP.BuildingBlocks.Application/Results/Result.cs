using MyERP.BuildingBlocks.Application.Errors;

namespace MyERP.BuildingBlocks.Application.Results
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public AppError Error { get; }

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

        public static Result Success() => new(true, AppError.None);
        public static Result Failure(AppError error) => new(false, error);

        public static Result<TValue> Success<TValue>(TValue value) =>
            Result<TValue>.Success(value);

        public static Result<TValue> Failure<TValue>(AppError error) =>
            Result<TValue>.Failure(error);

        #endregion
    }

    public sealed class Result<TValue> : Result
    {
        private readonly TValue? _value;
        public TValue Value => IsSuccess ? _value! : throw new InvalidOperationException("Cannot access value of failed result.");
        private Result(TValue? value, bool isSuccess, AppError error) : base(isSuccess, error)
        {
            _value = value;
        }

        #region Factory Methods
        public static Result<TValue> Success(TValue value) =>
            new(value, true, AppError.None);
        public static Result<TValue> Failure(AppError error) =>
            new(default, false, error);
        #endregion

        #region Implicit Operators

        public static implicit operator Result<TValue>(TValue value) =>
            Success(value);

        public static implicit operator Result<TValue>(AppError error) =>
            Failure(error);

        #endregion
    }

}
