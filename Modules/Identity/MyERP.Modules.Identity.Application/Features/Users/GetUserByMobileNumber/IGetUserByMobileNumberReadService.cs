using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber
{
    public interface IGetUserByMobileNumberReadService
    {
        Task<UserReadModel?> GetUserByMobileNumberAsync(MobileNumber mobileNumber, CancellationToken cancellationToken = default);
    }
}
