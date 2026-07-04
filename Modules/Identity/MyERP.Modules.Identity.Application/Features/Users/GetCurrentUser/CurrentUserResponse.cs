namespace MyERP.Modules.Identity.Application.Features.Users.GetCurrentUser
{
    public sealed record CurrentUserResponse(Guid UserId, string UserName, string Email, string FullName,
        IReadOnlyCollection<string> Roles, IReadOnlyCollection<string> Permissions);
}
