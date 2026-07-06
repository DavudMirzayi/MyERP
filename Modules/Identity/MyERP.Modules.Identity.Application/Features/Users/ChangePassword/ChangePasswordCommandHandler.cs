using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Abstractions.Security;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Models.Authentication;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.ChangePassword
{
    public sealed class ChangePasswordCommandHandler : IRequestHandler<ChangePasswordCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ICurrentUser _currentUser; // یا IUserContext بر اساس نامگذاری پروژه شما
        private readonly IIdentityUnitOfWork _unitOfWork;

        public ChangePasswordCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, ICurrentUser currentUser, IIdentityUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _currentUser = currentUser;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            // ۱. بررسی احراز هویت کاربر
            if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            {
                return Result.Failure(IdentityErrors.Authentication.SessionExpired());
            }

            // ۲. دریافت کاربر از دیتابیس
            var user = await _userRepository.GetByIdAsync(UserId.Create(_currentUser.UserId.Value), cancellationToken);
            if (user is null)
            {
                return Result.Failure(IdentityErrors.User.NotFound(_currentUser.UserId.Value));
            }

            // ۳. پیدا کردن متد ورود با پسورد
            var passwordMethod = user.LoginMethods
                .FirstOrDefault(x => x.Type == AuthenticationMethodType.Password);

            if (passwordMethod is null || string.IsNullOrWhiteSpace(passwordMethod.PasswordHash))
            {
                return Result.Failure(IdentityErrors.Password.ChangeNotAllowed());
            }

            // ۴. تایید پسورد فعلی
            var verifyResult = _passwordHasher.VerifyPassword(passwordMethod.PasswordHash, request.CurrentPassword);
            if (verifyResult == PasswordVerificationResult.Failed)
            {
                return Result.Failure(IdentityErrors.Password.InvalidCurrentPassword());
            }

            // ۵. هش کردن پسورد جدید و بروزرسانی
            var newHash = _passwordHasher.HashPassword(request.NewPassword);

            user.ChangePassword(passwordMethod, newHash);

            // ۶. ذخیره تغییرات
            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
