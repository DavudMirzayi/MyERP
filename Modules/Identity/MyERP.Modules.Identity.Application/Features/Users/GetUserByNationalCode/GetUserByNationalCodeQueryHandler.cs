using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByNationalCode
{
    internal sealed class GetUserByNationalCodeQueryHandler : IQueryHandler<GetUserByNationalCodeQuery, UserDetailsDto>
    {
        private readonly IGetUserByNationalCodeReadService _readService;

        public GetUserByNationalCodeQueryHandler(IGetUserByNationalCodeReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByNationalCodeQuery request, CancellationToken cancellationToken)
        {
            var nationalCodeResult = NationalCode.Create(request.NationalCode);

            if (nationalCodeResult.IsFailure)
                return Result.Failure<UserDetailsDto>(nationalCodeResult.Error);

            var user = await _readService.GetUserByNationalCodeAsync(nationalCodeResult.Value, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFoundByNationalCode(request.NationalCode);

            return Result.Success(user);
        }
    }
}
