using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser;
using MyERP.Modules.Identity.Contracts.Abstractions;
using MyERP.Modules.Identity.Contracts.Features.Authentication.RegisterUser;
using MyERP.Modules.Identity.Contracts.Features.Users.CreateUserByAdmin;

namespace MyERP.Modules.Identity.Infrastructure.Services
{
    internal class IdentityUserProvisioningService : IIdentityUserProvisioningService
    {
        private readonly ISender _sender;

        public IdentityUserProvisioningService(ISender sender)
        {
            _sender = sender;
        }
        public async Task<Result<RegisterUserResult>> RegisterUserAsync(RegisterUserRequest request, CancellationToken cancellationToken = default)
        {
            var result = await _sender.Send(new RegisterUserCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.MobileNumber,
                request.NationalCode,
                request.UserName,
                request.Password,
                request.ConfirmPassword), cancellationToken);

            if (result.IsFailure)
                return Result.Failure<RegisterUserResult>(result.Error);

            return Result.Success(new RegisterUserResult(result.Value.UserId, result.Value.Email, result.Value.UserName, result.Value.EmailConfirmed));

            //return result.Map(x => new RegisterUserResult(x.UserId, x.Email, x.UserName, x.EmailConfirmed));
        }

        public async Task<Result<CreateUserByAdminResult>> CreateUserByAdminAsync(CreateUserByAdminRequest request, CancellationToken cancellationToken = default)
        {

            var result = await _sender.Send(new RegisterUserCommand(
                request.FirstName,
                request.LastName,
                request.Email,
                request.MobileNumber,
                request.NationalCode,
                request.UserName,
                request.Password,
                request.ConfirmPassword), cancellationToken);

            if (result.IsFailure)
            {
                return Result.Failure<CreateUserByAdminResult>(result.Error);
            }

            return Result.Success(new CreateUserByAdminResult(result.Value.UserId, result.Value.Email, result.Value.UserName, result.Value.EmailConfirmed));

            //  return result.Map(x => new CreateUserByAdminResult(x.UserId, x.Email, x.UserName, x.EmailConfirmed));
        }
    }
}
