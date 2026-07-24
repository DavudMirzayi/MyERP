using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserById
{
    internal sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, GetUserByIdQueryResponse>
    {
        private readonly IGetUserByIdReadService _readService;

        public GetUserByIdQueryHandler(IGetUserByIdReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<GetUserByIdQueryResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _readService.GetAsync(request.UserId, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFound(request.UserId);

            return Result.Success(user);
        }
    }
}
