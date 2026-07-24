namespace MyERP.Modules.Identity.Contracts.Features.Authentication.RegisterUser
{

    public sealed record RegisterUserRequest(
            string FirstName,
            string LastName,
            string? NationalCode,
            string Email,
            string MobileNumber,
            string UserName,
            string Password,
            string ConfirmPassword);
}
