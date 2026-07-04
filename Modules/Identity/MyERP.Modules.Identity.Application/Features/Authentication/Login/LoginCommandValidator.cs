using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Login
{

    /// <summary>
    /// اعتبارسنجی اولیه داده‌های ورودی برای عملیات Login.
    /// 
    /// توجه:
    /// این Validator فقط ساختار داده را بررسی می‌کند.
    /// بررسی‌های امنیتی (مثل صحت رمز عبور یا قفل بودن حساب)
    /// در Handler انجام می‌شوند.
    /// </summary>
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            /// <summary>
            /// شناسه ورود نمی‌تواند خالی باشد.
            /// </summary>
            RuleFor(x => x.Identifier).NotEmpty().MaximumLength(256);

            /// <summary>
            /// رمز عبور باید وجود داشته باشد.
            /// </summary>
            RuleFor(x => x.Password).NotEmpty().MinimumLength(6);

            /// <summary>
            /// DeviceId اگر ارسال شود نباید بیش از حد طولانی باشد.
            /// </summary>
            RuleFor(x => x.DeviceId).MaximumLength(200).When(x => x.DeviceId != null);

            RuleFor(x => x.IpAddress).MaximumLength(64).When(x => x.IpAddress != null);

            RuleFor(x => x.UserAgent).MaximumLength(500).When(x => x.UserAgent != null);

        }
    }
}
