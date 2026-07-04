using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.RemoveRole
{
    public sealed class RemoveRoleCommandHandler : IRequestHandler<RemoveRoleCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public RemoveRoleCommandHandler(IUserRepository userRepository, IRoleRepository roleRepository, IIdentityUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(RemoveRoleCommand request, CancellationToken cancellationToken)
        {
            var userId = UserId.Create(request.UserId);

            var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
            if (user == null)
                return Result.Failure(IdentityErrors.User.NotFound(request.UserId));

            var role = await _roleRepository.GetByNameAsync(request.RoleName, cancellationToken);
            if (role == null)
                return Result.Failure(IdentityErrors.Role.NotFoundByName(request.RoleName));

            // فرض: متد RemoveRole در موجودیت User
            user.RemoveRole(role.Id);

            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }

}
