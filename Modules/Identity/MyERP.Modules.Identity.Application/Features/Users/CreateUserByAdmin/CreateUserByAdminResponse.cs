namespace MyERP.Modules.Identity.Application.Features.Users.CreateUserByAdmin
{
    public sealed record CreateUserByAdminResponse(Guid UserId, string Email, string? UserName, bool EmailConfirmed);
}
