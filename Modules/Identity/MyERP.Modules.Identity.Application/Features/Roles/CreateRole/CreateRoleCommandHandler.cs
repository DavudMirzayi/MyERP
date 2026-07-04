using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Repositories;

namespace MyERP.Modules.Identity.Application.Features.Roles.CreateRole
{
    internal sealed class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommand, Result<Guid>>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IIdentityUnitOfWork _unitOfWork;

        public CreateRoleCommandHandler(IRoleRepository roleRepository, IIdentityUnitOfWork unitOfWork)
        {
            _roleRepository = roleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            if (await _roleRepository.ExistsByNameAsync(request.Name, cancellationToken))
                return Result.Failure<Guid>(IdentityErrors.Role.NameAlreadyExists(request.Name));

            var role = Role.Create(request.Name, request.Description);

            await _roleRepository.AddAsync(role, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(role.Id.Value);
        }
    }
}
