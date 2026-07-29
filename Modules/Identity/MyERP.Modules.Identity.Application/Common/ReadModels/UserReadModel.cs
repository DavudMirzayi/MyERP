using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.ValueObjects;

// این کلاس جدید است اما فقط در لایه Application دیده می‌شود
// این کلاس فقط برای جابجایی دیتا بین دو لایه داخلی است و به بیرون درز نمی‌کند.

namespace MyERP.Modules.Identity.Application.Common.ReadModels
{
    public sealed record UserReadModel(
    UserId Id,
    TenantId TenantId,
    string FirstName,
    string LastName,
    string? Email,
    string? MobileNumber,
    string? NationalCode,
    string? UserName,
    UserStatus Status,
    bool EmailConfirmed,
    bool MobileConfirmed,
    List<UserRoleDto> Roles);
}
