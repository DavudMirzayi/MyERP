using FluentValidation;
using MyERP.BuildingBlocks.Application.Errors;

namespace MyERP.BuildingBlocks.Application.Exceptions
{
    public static class FluentValidationExtensions
    {
        public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(this IRuleBuilderOptions<T, TProperty> ruleBuilder, AppError error)
        {
            return ruleBuilder.WithErrorCode(error.Code).WithMessage(error.DefaultMessage);
        }
    }
}
