namespace MyERP.Modules.Identity.Contracts.Features.DTOs
{
    public sealed record UserDetailsDto(
    Guid UserId,
    Guid TenantId,
    string FirstName,
    string LastName,
    string FullName,
    string? Email,
    string? PhoneNumber,
    string? NationalCode,
    string? UserName,
    UserStatusInfoDto Status,
    bool EmailConfirmed,
    bool PhoneConfirmed,
    List<UserRoleDto> UserRoles);
}
