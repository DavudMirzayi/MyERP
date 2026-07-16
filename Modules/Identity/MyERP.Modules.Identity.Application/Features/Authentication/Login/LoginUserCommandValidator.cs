using FluentValidation;

/// <summary>
/// اعتبارسنجی اولیه داده‌های ورودی برای عملیات Login.
/// 
/// توجه:
/// این Validator فقط ساختار داده را بررسی می‌کند.
/// بررسی‌های امنیتی (مثل صحت رمز عبور یا قفل بودن حساب)
/// در Handler انجام می‌شوند.
/// </summary>
namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
{
    public sealed class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
    {
        public LoginUserCommandValidator()
        {
            /// <summary>
            /// شناسه ورود نمی‌تواند خالی باشد.
            /// </summary>
                 RuleFor(x => x.Identifier)
                .NotEmpty().WithErrorCode("Identity.Identifier.Required")
                .MinimumLength(6).WithErrorCode("Identity.Identifier.TooPour")
                .MaximumLength(256).WithErrorCode("Identity.Identifier.TooLong");

            RuleFor(x => x.Password)
                .NotEmpty().WithErrorCode("Identity.Password.Required")
                .MinimumLength(6).WithErrorCode("Identity.Password.MinimumLength")
                .MaximumLength(128).WithErrorCode("Identity.Password.MaximumLength");

            RuleFor(x => x.DeviceId).MaximumLength(128).When(x => !string.IsNullOrWhiteSpace(x.DeviceId));

            RuleFor(x => x.IpAddress).MaximumLength(64).When(x => !string.IsNullOrWhiteSpace(x.IpAddress));

            RuleFor(x => x.UserAgent).MaximumLength(512).When(x => !string.IsNullOrWhiteSpace(x.UserAgent)); ;
        }
    }
}
