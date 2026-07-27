using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName
{
    public interface IGetUserByUserNameReadService
    {
        Task<UserDetailsDto?> GetUserByUserNameAsync(UserName userName, CancellationToken cancellationToken = default);
    }
}
