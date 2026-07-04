using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.LogoutAllSessions
{
    public sealed class LogoutAllSessionsCommandValidator : AbstractValidator<LogoutAllSessionsCommand>
    {
        public LogoutAllSessionsCommandValidator()
        {
            RuleFor(x => x.DeviceId)
                .MaximumLength(128);

            RuleFor(x => x.IpAddress)
                .MaximumLength(64);

            RuleFor(x => x.UserAgent)
                .MaximumLength(512);
        }
    }
}
