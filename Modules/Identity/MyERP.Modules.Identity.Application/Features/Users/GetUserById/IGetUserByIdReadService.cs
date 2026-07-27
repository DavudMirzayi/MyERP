using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public interface IGetUserByIdReadService
    {
        Task<UserDetailsDto?> GetAsync(UserId userId, CancellationToken cancellationToken = default);
    }
}
