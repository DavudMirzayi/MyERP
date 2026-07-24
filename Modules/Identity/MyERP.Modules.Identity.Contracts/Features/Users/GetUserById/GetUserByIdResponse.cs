namespace MyERP.Modules.Identity.Contracts.Features.Users.GetUserById
{
    public sealed record GetUserByIdResponse(
        Guid UserId,
        Guid TenantId,
        string FirstName,
        string LastName,
        string FullName,
        string Email,
        string? PhoneNumber,
        string? NationalCode,
        string? UserName,
        string Status,
        bool EmailConfirmed,
        bool PhoneConfirmed,
        IReadOnlyCollection<string> Roles);
}
