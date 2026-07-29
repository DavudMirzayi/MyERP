using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode
{
    public interface IGetUserByNationalCodeReadService
    {
        Task<UserReadModel?> GetUserByNationalCodeAsync(NationalCode nationalCode, CancellationToken cancellationToken = default);
    }
}
