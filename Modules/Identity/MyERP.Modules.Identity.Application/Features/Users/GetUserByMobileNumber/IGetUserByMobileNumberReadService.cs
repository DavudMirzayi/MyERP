using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber
{
    public interface IGetUserByMobileNumberReadService
    {
        Task<UserDetailsDto?> GetUserByMobileNumberAsync(MobileNumber mobileNumber, CancellationToken cancellationToken = default);
    }
}
