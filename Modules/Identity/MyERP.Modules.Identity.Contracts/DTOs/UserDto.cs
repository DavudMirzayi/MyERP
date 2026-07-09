namespace MyERP.Modules.Identity.Contracts.DTOs
{
    public sealed record UserDto(
         string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string? NationalCode,
        string? UserName
        )
    {
    }
}
