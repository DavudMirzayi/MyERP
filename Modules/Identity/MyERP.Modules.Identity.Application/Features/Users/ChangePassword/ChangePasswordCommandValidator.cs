using FluentValidation;
using MyERP.BuildingBlocks.Application.Exceptions;
using MyERP.Modules.Identity.Application.Errors;

namespace MyERP.Modules.Identity.Application.Features.Users.ChangePassword
{
    public sealed class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordCommandValidator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty();

            // با استفاده از اکستنشن متد
            // باعث می‌شود کدهای ولیدیتور بسیار تمیزتر بماند و دقیقاً از همان شیء اپ‌اررور که در کل سیستم تعریف ‌شده است استفاده کند.
            RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).NotEqual(x => x.CurrentPassword).WithError(IdentityErrors.Password.ReusedPassword());

            RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithError(IdentityErrors.Registration.PasswordMismatch());


            //// بدون استفاده از اکستنشن متد
            //RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(6).NotEqual(x => x.CurrentPassword).WithErrorCode(IdentityErrors.Password.ReusedPassword().Code)
            //  .WithMessage(IdentityErrors.Password.ReusedPassword().DefaultMessage);

            //RuleFor(x => x.ConfirmPassword).Equal(x => x.NewPassword).WithErrorCode(IdentityErrors.Registration.PasswordMismatch().Code)
            //    .WithMessage(IdentityErrors.Registration.PasswordMismatch().DefaultMessage);
        }
    }
}
