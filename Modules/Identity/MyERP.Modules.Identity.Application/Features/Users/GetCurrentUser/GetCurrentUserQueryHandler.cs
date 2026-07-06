using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetCurrentUser
{
    public sealed class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserResponse>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUser _currentUser;

        public GetCurrentUserQueryHandler(IUserRepository userRepository, ICurrentUser currentUser)
        {
            _userRepository = userRepository;
            _currentUser = currentUser;
        }

        public async Task<Result<CurrentUserResponse>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
        {
            if (!_currentUser.IsAuthenticated || _currentUser.UserId == null)
                return Result.Failure<CurrentUserResponse>(IdentityErrors.Authentication.InvalidToken("No session found"));

            var user = await _userRepository.GetByIdAsync(UserId.Create(_currentUser.UserId.Value), cancellationToken);

            if (user == null) 
                return Result.Failure<CurrentUserResponse>(IdentityErrors.User.NotFound(_currentUser.UserId.Value));

            return new CurrentUserResponse(user.Id.Value, user.UserName.Value, user.Email.Value, user.FullName.ToString(), _currentUser.Roles, _currentUser.Permissions);
        }


    }
}
