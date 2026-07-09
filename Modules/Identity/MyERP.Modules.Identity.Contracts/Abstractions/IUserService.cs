using MyERP.Modules.Identity.Contracts.DTOs;

namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
