namespace MyERP.Modules.Identity.Contracts.Features.Users.CreateUser
{
    public sealed record CreateUserRequest(
    string FirstName,
    string LastName,
    string? NationalCode,
    string Email,
    string MobileNumber,
    string UserName,
    string Password,
    string ConfirmPassword,
    IReadOnlyCollection<string> Roles);
}
