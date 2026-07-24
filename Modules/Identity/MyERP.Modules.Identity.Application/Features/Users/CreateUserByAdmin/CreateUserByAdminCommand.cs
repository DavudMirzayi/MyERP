using MyERP.BuildingBlocks.Application.Abstractions.Messaging;


namespace MyERP.Modules.Identity.Application.Features.Users.CreateUserByAdmin
{
    public sealed record CreateUserByAdminCommand(
            Guid UserId,
            string FirstName,
            string LastName,
            string? NationalCode,
            string Email,
            string MobileNumber,
            string UserName,
            string Status,
            string Password,
            string ConfirmPassword,
            IReadOnlyCollection<string> Roles) : ICommand<CreateUserByAdminResponse>;
}
