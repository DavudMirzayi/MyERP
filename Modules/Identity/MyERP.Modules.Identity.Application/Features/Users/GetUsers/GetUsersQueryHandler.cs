using MediatR;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUsers
{
    public sealed class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, Result<IReadOnlyCollection<UserListDto>>>
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserStatusLocalizer _localizer;
        public GetUsersQueryHandler(IUserRepository userRepository, IRoleRepository roleRepository, IUserStatusLocalizer localizer)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _localizer = localizer;
        }

        public async Task<Result<IReadOnlyCollection<UserListDto>>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _userRepository.GetAllAsync(cancellationToken);

            // دریافت تمام نقش‌ها برای مپ کردن نام‌ها (برای پرفورمنس بهتر)
            var roles = await _roleRepository.GetAllAsync(cancellationToken);

            var response = users.Select(u => {
                var roleNames = u.Roles.Select(ur => roles.FirstOrDefault(r => r.Id == ur.RoleId)?.Name ?? "Unknown").ToList();

                return new UserListDto(
                    u.Id.Value,
                    u.UserName.Value,
                    u.Email.Value,
                    u.FullName.ToString(),
                    u.Status == UserStatus.Active,
                    u.Status == UserStatus.Suspended,
                    roleNames
                );
            }).ToList();

            return Result.Success<IReadOnlyCollection<UserListDto>>((IReadOnlyCollection<UserListDto>)response);
        }

    }
}
