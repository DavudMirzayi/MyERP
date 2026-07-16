namespace MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser
{
    public sealed record RegisterUserResponse(Guid UserId, string Email, string? UserName, bool EmailConfirmed);
}
