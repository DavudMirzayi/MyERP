namespace MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser
{
    public sealed record CreateUserResponse(Guid UserId, string Email, string? UserName, bool EmailConfirmed);
}
