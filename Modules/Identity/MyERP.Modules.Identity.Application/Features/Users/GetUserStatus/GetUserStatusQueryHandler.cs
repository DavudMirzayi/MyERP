using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Common.Localization;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Mapping;
using MyERP.Modules.Identity.Contracts.Features.DTOs;

namespace MyERP.Modules.Identity.Application.Features.Users.GetUserStatus
{
    internal sealed class GetUserStatusQueryHandler : IQueryHandler<GetUserStatusQuery, UserStatusInfoDto>
    {
        private readonly IGetUserStatusReadService _readService;
        private readonly IUserStatusLocalizer _localizer;
        public GetUserStatusQueryHandler(IGetUserStatusReadService readService, IUserStatusLocalizer localizer)
        {
            _readService = readService;
            _localizer = localizer;
        }

        public async Task<Result<UserStatusInfoDto>> Handle(GetUserStatusQuery request, CancellationToken cancellationToken)
        {
            // در اینجا هم با یک کوئری وضعیت را می‌گیریم و NotFound را مدیریت می‌کنیم
            var status = await _readService.GetUserStatusAsync(request.UserId, cancellationToken);

            if (status is null)
            {
                return Result.Failure<UserStatusInfoDto>(IdentityErrors.User.NotFound(request.UserId));
            }

            var statusDto = UserStatusMapper.ToStatusInfoDto(status.Value, _localizer);

            return Result.Success(statusDto);
        }
    }
}

//internal sealed class GetUserStatusQueryHandler : IQueryHandler<GetUserStatusQuery, UserStatusInfoDto>
//{
//    private readonly IGetUserStatusReadService _readService;
//    private readonly IGetUserByIdReadService _getUserReadService;
//    public GetUserStatusQueryHandler(IGetUserStatusReadService readService, IGetUserByIdReadService getUserReadService)
//    {
//        _readService = readService;
//        _getUserReadService = getUserReadService;
//    }

//    public async Task<Result<UserStatusInfoDto>> Handle(GetUserStatusQuery request, CancellationToken cancellationToken)
//    {
//        var user = await _getUserReadService.GetAsync(request.UserId, cancellationToken);

//        if (user is null)
//            return IdentityErrors.User.NotFound(request.UserId);

//        var status = await _readService.GetUserStatusAsync(request.UserId, cancellationToken);

//        var statusDto = UserStatusMapper.ToStatusInfoDto(status.Value);

//        return Result.Success(statusDto);
//    }
//}
