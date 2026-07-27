using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Contracts.Features.Authentication.RegisterUser;
using MyERP.Modules.Identity.Contracts.Features.Users.CreateUserByAdmin;

namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IIdentityUserProvisioningService
    {
        Task<Result<RegisterUserResult>> RegisterUserAsync(RegisterUserRequest request, CancellationToken cancellationToken = default);
        Task<Result<CreateUserByAdminResult>> CreateUserByAdminAsync(CreateUserByAdminRequest request, CancellationToken cancellationToken = default);
    }
}
