namespace MyERP.Modules.Identity.Contracts.Features.Users.CreateUserByAdmin
{
    public sealed record CreateUserByAdminRequest(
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
