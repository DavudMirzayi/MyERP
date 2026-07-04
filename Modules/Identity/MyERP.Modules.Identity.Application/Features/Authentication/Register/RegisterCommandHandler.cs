using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Authentication.Register
{
    internal sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result<RegisterResultDto>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Result<RegisterResultDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(request.TenantId, out var tenantGuid))
                return Result.Failure<RegisterResultDto>(IdentityErrors.Tenant.InvalidId(request.TenantId));

            var userName = UserName.Create(request.UserName);
            var tenantId = TenantId.Create(tenantGuid);
            var email = Email.Create(request.Email);

            var emailExists = await _userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken);
            if (emailExists)
                return Result.Failure<RegisterResultDto>(IdentityErrors.User.EmailAlreadyExists(request.Email));


            var fullName = new FullName(request.FirstName, request.LastName);

            PhoneNumber? phoneNumber = null;
            NationalCode? nationalCode = null;

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                phoneNumber = PhoneNumber.Create(request.PhoneNumber);

            if (!string.IsNullOrWhiteSpace(request.NationalCode))
                nationalCode = NationalCode.Create(request.NationalCode);

            var user = User.Register(tenantId, userName, fullName, email, phoneNumber, nationalCode);

            var passwordHash = _passwordHasher.HashPassword(request.Password);

            user.AddLoginMethod(
                AuthenticationMethodType.Password,
                passwordHash: passwordHash,
                isPrimary: true);

            await _userRepository.AddAsync(user, cancellationToken);

            var response = new RegisterResultDto(
                user.Id,
                user.Email.ToString(),
                user.EmailConfirmed);

            return Result.Success(response);
        }


        //public async Task<Result<RegisterCommandResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        //{
        //    if (!Guid.TryParse(request.TenantId, out var tenantGuid))
        //    {
        //        return Result.Failure<RegisterCommandResponse>(AppError.Validation(code: "Identity.Tenant.InvalidId", defaultMessage: "Tenant id is invalid."));
        //    }

        //    var tenantId = TenantId.Create(tenantGuid);


        //    var email = Email.Create(request.Email);

        //    var emailExists = await _userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken);

        //    if (emailExists)
        //    {
        //        return Result.Failure<RegisterCommandResponse>(AppError.Conflict(code: "Identity.User.EmailAlreadyExists", defaultMessage: "Email already exists in this tenant."));

        //    }

        //    var fullName = new FullName(request.FirstName, request.LastName);

        //    PhoneNumber? phoneNumber = null;
        //    NationalCode? nationalCode = null;

        //    if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
        //    {
        //        phoneNumber = PhoneNumber.Create(request.PhoneNumber);
        //    }

        //    var user = User.Register(tenantId, fullName, email, phoneNumber, nationalCode);

        //    var passwordHash = _passwordHasher.HashPassword(request.Password);

        //    user.AddLoginMethod(AuthenticationMethodType.Password, passwordHash: passwordHash, isPrimary: true);

        //    await _userRepository.AddAsync(user, cancellationToken);

        //    var response = new RegisterCommandResponse(user.Id, user.Email.ToString(), user.EmailConfirmed);

        //    return Result.Success(response);
        //}
    }
}
