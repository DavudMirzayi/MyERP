using MediatR;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.Modules.Identity.Application.Errors;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Application.Features.Users.GetMySessions
{
    public sealed class GetMySessionsQueryHandler : IRequestHandler<GetMySessionsQuery, Result<IReadOnlyCollection<MySessionResponse>>>
    {
        private readonly IUserTokenRepository _tokenRepository;
        private readonly ICurrentUser _currentUser;

        public GetMySessionsQueryHandler(
            IUserTokenRepository tokenRepository,
            ICurrentUser currentUser)
        {
            _tokenRepository = tokenRepository;
            _currentUser = currentUser;
        }

        public async Task<Result<IReadOnlyCollection<MySessionResponse>>> Handle(
            GetMySessionsQuery request,
            CancellationToken cancellationToken)
        {
            // UserId null یعنی کاربر احراز هویت نشده
            if (_currentUser.UserId is null)
                return Result.Failure<IReadOnlyCollection<MySessionResponse>>(IdentityErrors.User.Unauthenticated(""));

            // تبدیل Guid به UserId Value Object
            var userId = UserId.Create(_currentUser.UserId.Value);

            var activeTokens = await _tokenRepository.GetActiveTokensByUserIdAsync(
                userId,
                IdentityTokenTypes.RefreshToken,
                cancellationToken);

            var responses = activeTokens
                .Select(t => new MySessionResponse(
                    t.Id,
                    t.DeviceName,
                    t.IpAddress,
                    t.UserAgent,
                    t.CreatedAtUtc,
                    t.ExpiresAtUtc,
                    t.SessionId == _currentUser.SessionId))
                .ToList();

            return Result.Success<IReadOnlyCollection<MySessionResponse>>(responses);
        }
    }

    //public sealed class GetMySessionsQueryHandler : IRequestHandler<GetMySessionsQuery, Result<IReadOnlyCollection<MySessionResponse>>>
    //{
    //    private readonly IUserTokenRepository _tokenRepository;
    //    private readonly ICurrentUser _currentUser;

    //    public GetMySessionsQueryHandler(IUserTokenRepository tokenRepository, ICurrentUser currentUser)
    //    {
    //        _tokenRepository = tokenRepository;
    //        _currentUser = currentUser;
    //    }

    //    public async Task<Result<IReadOnlyCollection<MySessionResponse>>> Handle(GetMySessionsQuery request, CancellationToken cancellationToken)
    //    {
    //        if (_currentUser.UserId == null) return Result.Failure<IReadOnlyCollection<MySessionResponse>>(IdentityErrors.User.NotFound(_currentUser.UserId.Value));

    //    توجه: نیاز است متد GetActiveSessionsByUserIdAsync را به IUserTokenRepository اضافه کنی
    //    یا از یک Query اختصاصی در لایه Infrastructure استفاده کنی.
    //         در اینجا فرض می‌کنیم لیست توکن‌های فعال کاربر را می‌گیریم:
    //        var activeTokens = await _tokenRepository.GetActiveTokensByUserIdAsync(_currentUser.UserId, "RefreshToken", cancellationToken);

    //        var responses = activeTokens.Select(t => new MySessionResponse(t.Id, t.DeviceName, t.IpAddress, t.UserAgent,
    //            t.CreatedAtUtc, t.ExpiresAtUtc, t.SessionId == _currentUser.SessionId)).ToList();

    //        return Result.Success<IReadOnlyCollection<MySessionResponse>>(responses);
    //    }
    //}
}
