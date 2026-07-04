using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Logout
{
    public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(x => x)
                .Must(x =>
                    !string.IsNullOrWhiteSpace(x.RefreshToken) ||
                    !string.IsNullOrWhiteSpace(x.SessionId))
                .WithMessage("RefreshToken or SessionId is required.");

            RuleFor(x => x.RefreshToken)
                .MaximumLength(2048);

            RuleFor(x => x.SessionId)
                .MaximumLength(64);

            RuleFor(x => x.DeviceId)
                .MaximumLength(128);

            RuleFor(x => x.IpAddress)
                .MaximumLength(64);

            RuleFor(x => x.UserAgent)
                .MaximumLength(512);
        }
    }
}
