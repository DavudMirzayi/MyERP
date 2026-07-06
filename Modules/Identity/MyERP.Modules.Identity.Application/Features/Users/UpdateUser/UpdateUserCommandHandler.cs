using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.UpdateUser
{
    public sealed class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(IUserRepository userRepository, IIdentityUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // ۱. ایجاد اشیاء مقداری با استفاده از Create (رفع خطای Inaccessible)
            var userId = UserId.Create(request.UserId);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return Result.Failure(IdentityErrors.User.NotFound(request.UserId));

            // ۲. ایجاد Value Objectها با متد استاتیک
            var userName = UserName.Create(request.UserName);
            var email = Email.Create(request.Email);

            // ۳. رفع خطای FullName با پاس دادن دو پارامتر
            //   var fullName = FullName.Create(request.FirstName, request.LastName);
            var userFullName = FullName.Create(request.userFullName.FirstName, request.userFullName.LastName);

            // ۴. اعمال تغییرات در دامین
            user.Update(userName.Value, email.Value, userFullName.Value);

            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

    }
}

