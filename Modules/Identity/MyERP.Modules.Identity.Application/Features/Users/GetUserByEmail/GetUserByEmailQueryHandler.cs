using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Contracts.Features.DTOs;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserByEmail
{
    internal sealed class GetUserByEmailQueryHandler : IQueryHandler<GetUserByEmailQuery, UserDetailsDto>
    {
        private readonly IGetUserByEmailReadService _readService;

        public GetUserByEmailQueryHandler(IGetUserByEmailReadService readService)
        {
            _readService = readService;
        }

        public async Task<Result<UserDetailsDto>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
        {
            var emailResult = Email.Create(request.Email);

            if (emailResult.IsFailure)
                return Result.Failure<UserDetailsDto>(emailResult.Error);

            var user = await _readService.GetUserByEmailAsync(emailResult.Value, cancellationToken);

            if (user is null)
                return IdentityErrors.User.NotFoundByNationalCode(request.Email);

            return Result.Success(user);
        }
    }
}
