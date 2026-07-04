namespace MyERP.Modules.Identity.Api.Features.Users.ChangePassword
{
    public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword, string ConfirmPassword);
}
