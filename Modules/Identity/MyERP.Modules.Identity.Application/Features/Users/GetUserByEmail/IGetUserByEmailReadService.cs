using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail
{
    public interface IGetUserByEmailReadService
    {
        Task<UserDetailsDto?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken = default);
    }
}
