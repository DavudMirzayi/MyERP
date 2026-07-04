namespace MyERP.Modules.Identity.Api.Features.Authentication.Login
{
    public sealed record LoginRequest(string Identifier, string Password, string? DeviceId);
}
