using FluentValidation;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser
{
    public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            When(x => !string.IsNullOrWhiteSpace(x.UserName), () =>
            {
                RuleFor(x => x.UserName)
                    .MinimumLength(3).WithErrorCode("Identity.UserName.TooShort")
                    .MaximumLength(50).WithErrorCode("Identity.UserName.TooLong")
                    .Matches("^[a-zA-Z0-9_]+$").WithErrorCode("Identity.UserName.InvalidFormat");
            });

            RuleFor(x => x.Email)
                .NotEmpty().WithErrorCode("Identity.Email.Required")
                .EmailAddress().WithErrorCode("Identity.Email.InvalidFormat")
                .MaximumLength(100).WithErrorCode("Identity.Email.TooLong");

            RuleFor(x => x.Password)
                .NotEmpty().WithErrorCode("Identity.Password.Required")
                .MinimumLength(8).WithErrorCode("Identity.Password.TooShort")
                .Matches("[A-Z]").WithErrorCode("Identity.Password.MissingUppercase")
                .Matches("[a-z]").WithErrorCode("Identity.Password.MissingLowercase")
                .Matches("[0-9]").WithErrorCode("Identity.Password.MissingDigit")
                .Matches("[^a-zA-Z0-9]").WithErrorCode("Identity.Password.MissingSpecialChar");

            RuleFor(x => x.ConfirmPassword).Equal(x => x.Password)
               .WithErrorCode("Identity.Password.ConfirmNotMatch").WithMessage("Passwords do not match.");

            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);

            RuleFor(x => x.FirstName)
                .NotEmpty().WithErrorCode("Identity.FirstName.Required")
                .MaximumLength(100).WithErrorCode("Identity.FirstName.TooLong");


            When(x => !string.IsNullOrEmpty(x.PhoneNumber), () =>
            {
                RuleFor(x => x.PhoneNumber).Matches(@"^\+?[1-9]\d{1,14}$");
            });

            When(x => !string.IsNullOrEmpty(x.NationalCode), () =>
            {
                RuleFor(x => x.NationalCode).Matches(@"^\d{10}$");
            });
        }
    }
}

