using MyERP.Modules.Identity.Application.Common.ReadModels;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail
{
    public interface IGetUserByEmailReadService
    {
        Task<UserReadModel?> GetUserByEmailAsync(Email email, CancellationToken cancellationToken = default);
    }
}
