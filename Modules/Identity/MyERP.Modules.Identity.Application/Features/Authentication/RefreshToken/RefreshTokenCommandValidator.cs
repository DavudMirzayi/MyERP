using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RefreshToken
{
    public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty()
                .MaximumLength(2048);

            RuleFor(x => x.DeviceId)
                .MaximumLength(128)
                .When(x => x.DeviceId != null);

            RuleFor(x => x.IpAddress)
                .MaximumLength(64);

            RuleFor(x => x.UserAgent)
                .MaximumLength(512);
        }
    }

}
