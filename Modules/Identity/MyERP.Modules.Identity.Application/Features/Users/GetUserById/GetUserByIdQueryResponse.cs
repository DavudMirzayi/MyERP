namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public sealed record GetUserByIdQueryResponse(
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
