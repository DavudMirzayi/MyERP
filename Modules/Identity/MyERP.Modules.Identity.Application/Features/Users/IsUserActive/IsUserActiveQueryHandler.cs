using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Domain.Enums;

namespace MyERP.Modules.Identity.Application.Features.Users.IsUserActive
{
    internal sealed class IsUserActiveQueryHandler : IQueryHandler<IsUserActiveQuery, bool>
    {
        private readonly IIsUserActiveReadService _readService;

        public IsUserActiveQueryHandler(IIsUserActiveReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<bool>> Handle(IsUserActiveQuery request, CancellationToken cancellationToken)
        {
            var status = await _readService.GetUserStatusAsync(request.UserId, cancellationToken);

            if (status is null)
            {
                return Result.Failure<bool>(IdentityErrors.User.NotFound(request.UserId));
            }

            return Result.Success(status == UserStatus.Active);
        }
    }
}
