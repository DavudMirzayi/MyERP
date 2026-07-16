namespace MyERP.Modules.Identity.Contracts.DTOs
{
    public sealed record UserDto(
    Guid UserId,
    Guid TenantId,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? NationalCode,
    string UserName,
    string Status,
    bool EmailConfirmed,
    bool PhoneConfirmed,
    IReadOnlyCollection<string> Roles);
}

//public sealed record UserDto(
//     string FirstName,
//    string LastName,
//    string Email,
//    string? PhoneNumber,
//    string? NationalCode,
//    string? UserName
//    )
//{
//}