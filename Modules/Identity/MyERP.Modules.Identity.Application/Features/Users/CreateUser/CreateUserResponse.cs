namespace MyERP.Modules.Identity.Application.Features.Users.CreateUser
{
    public sealed record CreateUserResponse(Guid UserId, string Email, string? UserName, bool EmailConfirmed);
}
