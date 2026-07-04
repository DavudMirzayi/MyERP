using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Register
{
    public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(x => x.TenantId).NotEmpty();
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password).NotEmpty().MinimumLength(8);

            When(x => !string.IsNullOrEmpty(x.PhoneNumber), () =>
            {
                RuleFor(x => x.PhoneNumber).Matches(@"^\+?[1-9]\d{1,14}$");
            });

            When(x => !string.IsNullOrEmpty(x.NationalCode), () =>
            {
                RuleFor(x => x.NationalCode).Matches(@"^\d{10}$");
            });

            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password)
                .WithMessage("Passwords do not match.");

        }
    }
}
