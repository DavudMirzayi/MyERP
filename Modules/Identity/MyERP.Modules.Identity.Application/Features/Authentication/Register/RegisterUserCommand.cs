using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Register
{
    public sealed record RegisterUserCommand(
        string TenantId,
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string? NationalCode,
        string? UserName,
        string Password,
        string ConfirmPassword) : ICommand<RegisterUserResponse>;
}
