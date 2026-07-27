using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByMobileNumber
{
    internal sealed class GetUserByMobileNumberQueryHandler : IQueryHandler<GetUserByMobileNumberQuery, UserDetailsDto>
    {
        private readonly IGetUserByMobileNumberReadService _readService;

        public GetUserByMobileNumberQueryHandler(IGetUserByMobileNumberReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByMobileNumberQuery request, CancellationToken cancellationToken)
        {
            var mobileNumberResult = MobileNumber.Create(request.MobileNumber);

            if (mobileNumberResult.IsFailure)
                return Result.Failure<UserDetailsDto>(mobileNumberResult.Error);

            var user = await _readService.GetUserByMobileNumberAsync(mobileNumberResult.Value, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFoundByMobileNumber(request.MobileNumber);

            return Result.Success(user);
        }

    }
}
