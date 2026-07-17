namespace MyERP.Modules.Identity.Contracts.Features.Users.CreateUser
{
    public sealed record CreateUserResult(
        Guid UserId,
        string Email,
        string UserName,
        bool EmailConfirmed);
}
