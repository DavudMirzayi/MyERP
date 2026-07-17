using MediatR;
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

namespace MyERP.Modules.Identity.Application.Features.Authentication.RegisterUser
{
    internal sealed class RegisterUserCommandHandler : ICommandHandler<RegisterUserCommand, RegisterUserResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITenantProvider _tenantProvider;
        private readonly IUnitOfWork _unitOfWork;

        public RegisterUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ITenantProvider tenantProvider, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tenantProvider = tenantProvider;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<RegisterUserResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            // ── Step 1: TenantId ────────────────────────────────
            // TenantId از context فعلی درخواست گرفته می‌شود، نه از request body
            var tenantGuid = _tenantProvider.GetCurrentTenantId();
            var tenantId = TenantId.Create(tenantGuid);

            // ── Step 2: Email────────────────────────────────
            var emailResult = Email.Create(request.Email);
            if (emailResult.IsFailure)
                return Result.Failure<RegisterUserResponse>(emailResult.Error);
            var email = emailResult.Value;

            // ── Step 3: FullName ────────────────────────────────
            var fullNameResult = FullName.Create(request.FirstName, request.LastName);
            if (fullNameResult.IsFailure)
                return Result.Failure<RegisterUserResponse>(fullNameResult.Error);
            var fullName = fullNameResult.Value;

            // ── Step 4: UserName (اختیاری) ────────────────────────
            UserName? userName = null;
            if (!string.IsNullOrWhiteSpace(request.UserName))
            {
                var userNameResult = UserName.Create(request.UserName);
                if (userNameResult.IsFailure)
                    return Result.Failure<RegisterUserResponse>(userNameResult.Error);
                userName = userNameResult.Value;
            }

            // ── Step 5: PhoneNumber (اختیاری) ────────────────────────────────
            MobileNumber? mobileNumber = null;
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var phoneResult = MobileNumber.Create(request.PhoneNumber);

                if (phoneResult.IsFailure)
                    return Result.Failure<RegisterUserResponse>(phoneResult.Error);

                mobileNumber = phoneResult.Value;
            }

            // ── Step 6: NationalCode (اختیاری) ────────────────────────
            NationalCode? nationalCode = null;
            if (!string.IsNullOrWhiteSpace(request.NationalCode))
            {
                var nationalCodeResult = NationalCode.Create(request.NationalCode);

                if (nationalCodeResult.IsFailure)
                    return Result.Failure<RegisterUserResponse>(nationalCodeResult.Error);

                nationalCode = nationalCodeResult.Value;
            }

            // ── Step 7: بررسی تکراری بودن (business rules) ────────────────
            if (await _userRepository.ExistsByEmailAsync(tenantId, email, cancellationToken))
                return Result.Failure<RegisterUserResponse>(IdentityErrors.User.EmailAlreadyExists(email.Value));

            if (mobileNumber is not null && await _userRepository.ExistsByMobileNumberAsync(tenantId, mobileNumber, cancellationToken))
                return Result.Failure<RegisterUserResponse>(IdentityErrors.User.MobileNumberAlreadyExists(mobileNumber.Value));

            if (userName is not null && await _userRepository.ExistsByUserNameAsync(tenantId, userName, cancellationToken))
                return Result.Failure<RegisterUserResponse>(IdentityErrors.User.UserNameAlreadyExists(userName.Value));

            // ── Step 8: ساخت User Aggregate ────────────────────────────
            var user = User.Register(tenantId: tenantId, email: email, fullName: fullName, userName: userName, mobileNumber: mobileNumber, nationalCode: nationalCode);

            // ── Step 9: افزودن Login Method ────────────────────────────
            var hashedPassword = _passwordHasher.HashPassword(request.Password);
            user.AddLoginMethod(AuthenticationMethodType.Password, hashedPassword, isPrimary: true);

            // ── Step 10: ذخیره در Repository ────────────────────────────
            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // ── Step 11: برگرداندن Response ────────────────────────────
            return Result.Success(new RegisterUserResponse(UserId: user.Id.Value, Email: user.Email.Value, UserName: user.UserName?.Value, EmailConfirmed: user.EmailConfirmed));
        }


    }
}
