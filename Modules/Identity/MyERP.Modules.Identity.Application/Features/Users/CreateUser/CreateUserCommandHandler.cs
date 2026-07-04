using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Tenancy;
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
        private readonly IIdentityUnitOfWork _unitOfWork;

        public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ITenantProvider tenantProvider, IIdentityUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tenantProvider = tenantProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            if (!_tenantProvider.HasTenant)
                return Result.Failure<Guid>(IdentityErrors.Tenant.NotResolved());

            var tenantId = TenantId.Create(_tenantProvider.TenantId);
            var email = Email.Create(request.Email);

            // ۱. بررسی تکراری نبودن ایمیل
            if (await _userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken))
                return Result.Failure<Guid>(IdentityErrors.User.EmailAlreadyExists(request.Email));

            // ۲. ساخت آبجکت کاربر با استفاده از Factory Method
            var user = User.Register(
                tenantId,
                UserName.Create(request.UserName),
                FullName.Create(request.FirstName, request.LastName),
                email,
                request.PhoneNumber != null ? PhoneNumber.Create(request.PhoneNumber) : null);

            // ۳. هش کردن پسورد و اضافه کردن متد ورود
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            user.AddLoginMethod(AuthenticationMethodType.Password, passwordHash: passwordHash, isPrimary: true);

            // ۴. ذخیره سازی
            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(user.Id.Value);
        }
    }

}
