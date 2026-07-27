namespace MyERP.Modules.Identity.Contracts.Features.DTOs
{
    public sealed record UserRoleDto(Guid Id, string RoleName);
}


//public sealed class UserRoleDto
//{
//    public Guid Id { get; init; }
//    public string Name { get; init; } = default!;
//}