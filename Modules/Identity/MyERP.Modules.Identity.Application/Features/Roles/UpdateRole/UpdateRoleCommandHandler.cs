using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Roles.UpdateRole
{
    internal sealed class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, Result>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public UpdateRoleCommandHandler(IRoleRepository roleRepository, IIdentityUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {
            var roleId = RoleId.Create(request.RoleId);
            var role = await _roleRepository.GetByIdAsync(roleId, cancellationToken);

            if (role is null)
                return Result.Failure(IdentityErrors.Role.NotFound(request.RoleId));

            // بررسی تکراری نبودن نام جدید (اگر نام تغییر کرده باشد)
            if (!role.Name.Equals(request.Name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                if (await _roleRepository.ExistsByNameAsync(request.Name, cancellationToken))
                    return Result.Failure(IdentityErrors.Role.NameAlreadyExists(request.Name));
            }

            role.Update(request.Name, request.Description ?? string.Empty);

            await _roleRepository.UpdateAsync(role, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }
    }
}
