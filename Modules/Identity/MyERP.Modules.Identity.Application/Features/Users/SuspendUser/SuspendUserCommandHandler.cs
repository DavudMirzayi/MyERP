using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.SuspendUser
{
    public sealed class SuspendUserCommandHandler : IRequestHandler<SuspendUserCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public SuspendUserCommandHandler(IUserRepository userRepository, IIdentityUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(SuspendUserCommand request, CancellationToken cancellationToken)
        {
            var userId = UserId.Create(request.UserId);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user is null)
                return Result.Failure(IdentityErrors.User.NotFound(request.UserId));

            // فرض بر این است که متد Suspend در انتیتی User تعریف شده است
            user.Suspend(request.Reason);

            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
