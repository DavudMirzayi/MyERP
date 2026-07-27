namespace MyERP.Modules.Identity.Contracts.Features.Users.CreateUserByAdmin
{
    public sealed record CreateUserByAdminResult(Guid UserId, string Email, string UserName, bool EmailConfirmed);
}
