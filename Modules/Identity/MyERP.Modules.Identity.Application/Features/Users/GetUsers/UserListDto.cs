namespace MyERP.Modules.Identity.Application.Features.Users.GetUsers
{
    public sealed record UserListDto(Guid Id, string UserName, string Email, string FullName, bool IsActive, bool IsSuspended, IReadOnlyCollection<string> Roles);
}
