namespace MyERP.Modules.Identity.Api.Features.Authentication.RegisterUser
{
    public sealed record RegisterUserResult(
    Guid UserId,
    string Email,
    string UserName,
    bool EmailConfirmed);
}
