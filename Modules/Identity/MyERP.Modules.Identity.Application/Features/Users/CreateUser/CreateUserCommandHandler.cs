using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Tenancy;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.CreateUser
{
    internal sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<Guid>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITenantProvider _tenantProvider;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITenantProvider tenantProvider,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tenantProvider = tenantProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(
            CreateUserCommand request,
            CancellationToken cancellationToken)
        {
            // ۱. بررسی Tenant
            if (!_tenantProvider.HasTenant)
                return Result.Failure<Guid>(IdentityErrors.Tenant.NotResolved());

            var tenantId = TenantId.Create(_tenantProvider.TenantId);

            // ۲. ساخت Value Objects باررسی خطا
            var emailResult = Email.Create(request.Email);
            if (emailResult.IsFailure)
                return Result.Failure<Guid>(emailResult.Error);

            var fullNameResult = FullName.Create(request.FirstName, request.LastName);
            if (fullNameResult.IsFailure)
                return Result.Failure<Guid>(fullNameResult.Error);

            var userNameResult = UserName.Create(request.UserName);
            if (userNameResult.IsFailure)
                return Result.Failure<Guid>(userNameResult.Error);

            // ۳. بررسی تکراری نبودن ایمیل
            if (await _userRepository.ExistsByEmailAsync(tenantId, emailResult.Value, cancellationToken))
                return Result.Failure<Guid>(IdentityErrors.User.EmailAlreadyExists(request.Email));

            // ۴. PhoneNumber اختیاری است
            PhoneNumber? phoneNumber = null;
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var phoneResult = PhoneNumber.Create(request.PhoneNumber);
                if (phoneResult.IsFailure)
                    return Result.Failure<Guid>(phoneResult.Error);

                phoneNumber = phoneResult.Value;
            }

            // ۵. ساخت User —ترتیب: tenantId, email, fullName, userName, phoneNumber
            var user = User.Register(
                tenantId,
                emailResult.Value,
                fullNameResult.Value,
                userNameResult.Value,
                phoneNumber);

            // ۶. هش کردن پسورد
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            user.AddLoginMethod(
                AuthenticationMethodType.Password,
                passwordHash: passwordHash,
                isPrimary: true);

            // ۷. ذخیره‌سازی
            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(user.Id.Value);
        }
    }

}
