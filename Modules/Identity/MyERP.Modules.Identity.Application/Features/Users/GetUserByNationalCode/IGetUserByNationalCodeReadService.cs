using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode
{
    public interface IGetUserByNationalCodeReadService
    {
        Task<UserDetailsDto?> GetUserByNationalCodeAsync(NationalCode nationalCode, CancellationToken cancellationToken = default);
    }
}
