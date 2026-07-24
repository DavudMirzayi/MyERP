using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Users.CreateUserByAdmin
{
    internal sealed class CreateUserByAdminCommandValidator : AbstractValidator<CreateUserByAdminCommand>
    {
        public CreateUserByAdminCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(x => x.MobileNumber)
                .NotEmpty()
                .MaximumLength(32);

            RuleFor(x => x.UserName)
                .NotEmpty()
                .MinimumLength(3)
                .MaximumLength(64);

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(8)
                .MaximumLength(128)
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one digit.");

            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password)
                .WithMessage("Password confirmation does not match.");

            RuleForEach(x => x.Roles!)
                .NotEmpty()
                .MaximumLength(128)
                .When(x => x.Roles is not null && x.Roles.Count > 0);

            RuleFor(x => x.Roles)
                .Must(HaveDistinctRoles)
                .WithMessage("Duplicate role names are not allowed.")
                .When(x => x.Roles is not null && x.Roles.Count > 0);

            RuleFor(x => x.NationalCode)
                .MaximumLength(16)
                .When(x => !string.IsNullOrWhiteSpace(x.NationalCode));
        }

        private static bool HaveDistinctRoles(IReadOnlyCollection<string>? roles)
        {
            if (roles is null || roles.Count == 0)
            {
                return true;
            }

            return roles.Count == roles
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
        }
    }

}
