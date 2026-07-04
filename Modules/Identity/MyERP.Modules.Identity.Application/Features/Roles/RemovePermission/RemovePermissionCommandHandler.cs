using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Roles.RemovePermission
{
    public class RemovePermissionCommandHandler : ICommandHandler<RemovePermissionCommand>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public RemovePermissionCommandHandler(IRoleRepository roleRepository, IIdentityUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(RemovePermissionCommand request, CancellationToken cancellationToken)
        {
            var roleId = RoleId.Create(request.RoleId);

            var role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);

            if (role is null)
                return Result.Failure(IdentityErrors.Role.NotFound(request.RoleId));

            var permission = new Permission(request.Group, request.Resource, request.Action);

            role.RemovePermission(permission);

            await _roleRepository.UpdateAsync(role, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
