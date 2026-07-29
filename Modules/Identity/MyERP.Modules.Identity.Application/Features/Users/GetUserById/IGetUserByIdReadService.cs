using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    public interface IGetUserByIdReadService
    {
        //Task<UserDetailsDto?> GetUserByIdAsync(UserId userId, CancellationToken cancellationToken = default);
        Task<UserReadModel?> GetUserReadModelByIdAsync(UserId userId, CancellationToken cancellationToken = default);

    }
}
