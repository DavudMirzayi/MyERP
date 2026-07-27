using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Abstractions.Tenancy;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.CreateUserByAdmin
{
    internal sealed class CreateUserByAdminCommandHandler : ICommandHandler<CreateUserByAdminCommand, CreateUserByAdminResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITenantProvider _tenantProvider;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserByAdminCommandHandler(IUserRepository userRepository, IRoleRepository roleRepository, IPasswordHasher passwordHasher, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _tenantProvider = tenantProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CreateUserByAdminResponse>> Handle(CreateUserByAdminCommand request, CancellationToken cancellationToken)
        {
            var tenantGuid = _tenantProvider.GetCurrentTenantId();
            var tenantId = TenantId.Create(tenantGuid);

            var emailResult = Email.Create(request.Email);
            if (emailResult.IsFailure)
                return Result.Failure<CreateUserByAdminResponse>(emailResult.Error);


            var fullNameResult = FullName.Create(request.FirstName, request.LastName);
            if (fullNameResult.IsFailure)
                return Result.Failure<CreateUserByAdminResponse>(fullNameResult.Error);


            var userNameResult = UserName.Create(request.UserName);
            if (userNameResult.IsFailure)
                return Result.Failure<CreateUserByAdminResponse>(userNameResult.Error);

            var mobileResult = MobileNumber.Create(request.MobileNumber);
            if (mobileResult.IsFailure)
                return Result.Failure<CreateUserByAdminResponse>(mobileResult.Error);


            var nationalCodeResult = NationalCode.Create(request.NationalCode);
            if (nationalCodeResult.IsFailure)
                return Result.Failure<CreateUserByAdminResponse>(nationalCodeResult.Error);

            var email = emailResult.Value;
            var fullName = fullNameResult.Value;
            var userName = userNameResult.Value;
            var mobileNumber = mobileResult.Value;
            var nationalCode = nationalCodeResult.Value;

            if (await _userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken))
                return Result.Failure<CreateUserByAdminResponse>(IdentityErrors.User.EmailAlreadyExists(email.Value));

            if (mobileNumber is not null &&
                await _userRepository.ExistsByMobileNumberAsync(tenantId, mobileNumber, cancellationToken))
                return Result.Failure<CreateUserByAdminResponse>(IdentityErrors.User.MobileNumberAlreadyExists(mobileNumber.Value));

            if (userName is not null &&
                await _userRepository.ExistsByUserNameAsync(tenantId, userName, cancellationToken))
                return Result.Failure<CreateUserByAdminResponse>(IdentityErrors.User.UserNameAlreadyExists(userName.Value));

            var user = User.CreateUserByAdmin(tenantId: tenantId, email: email, fullName: fullName, userName: userName, mobileNumber: mobileNumber, nationalCode: nationalCode);

            var hashedPassword = _passwordHasher.HashPassword(request.Password);
            user.AddLoginMethod(AuthenticationMethodType.Password, hashedPassword, isPrimary: true);

            foreach (var roleName in request.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var role = await _roleRepository.GetByNameAsync(roleName, cancellationToken);
                if (role is null)
                    return Result.Failure<CreateUserByAdminResponse>(IdentityErrors.Role.NotFoundByName(roleName));

                user.AssignRole(role.Id);
            }

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(new CreateUserByAdminResponse(UserId: user.Id.Value, Email: user.Email.Value, UserName: user.UserName?.Value, EmailConfirmed: user.EmailConfirmed));
        }

    }
}
