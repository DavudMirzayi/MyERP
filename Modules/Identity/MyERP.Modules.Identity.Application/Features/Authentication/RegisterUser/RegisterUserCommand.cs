using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser
{
    public sealed record RegisterUserCommand(
        string FirstName,
        string LastName,
        string Email,
        string? PhoneNumber,
        string? NationalCode,
        string? UserName,
        string Password,
        string ConfirmPassword) : ICommand<RegisterUserResponse>;
}
//public sealed record RegisterUserCommand(
//    string FirstName,
//    string LastName,
//    string Email,
//    string PhoneNumber,
//    string UserName,
//    string Password,
//    string ConfirmPassword,
//    string? NationalCode) : ICommand<RegisterUserResponse>