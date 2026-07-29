using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByUserName
{
    public interface IGetUserByUserNameReadService
    {
        Task<UserReadModel?> GetUserByUserNameAsync(UserName userName, CancellationToken cancellationToken = default);
    }
}
