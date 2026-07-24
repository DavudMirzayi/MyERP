using Microsoft.EntityFrameworkCore;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;
using MyERP.Modules.Identity.Contracts.Abstractions;
using MyERP.Modules.Identity.Contracts.Events;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Services
{
    internal sealed class IdentityAccessService : IUserAccessService
    {
        private readonly IdentityDbContext _dbContext;
        private readonly IEventBus _eventBus;

        public IdentityAccessService(IdentityDbContext dbContext, IEventBus eventBus)
        {
            _dbContext = dbContext;
            _eventBus = eventBus;
        }

        public async Task RevokeAllUserSessionsAsync(UserId userId, CancellationToken cancellationToken = default)
        {
            // ۱. یافتن نشست‌ها و توکن‌ها
            var sessions = await _dbContext.UserSessions.Where(x => x.UserId == userId).ToListAsync(cancellationToken);

            var refreshTokens = await _dbContext.UserTokens.Where(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken).ToListAsync(cancellationToken);

            // ۲. حذف از دیتابیس
            if (sessions.Count > 0)
                _dbContext.UserSessions.RemoveRange(sessions);

            if (refreshTokens.Count > 0)
                _dbContext.UserTokens.RemoveRange(refreshTokens);

            await _dbContext.SaveChangesAsync(cancellationToken);

            // ۳. انتشار رویداد یکپارچگی برای اطلاع‌رسانی به سایر بخش‌ها (مثلاً Gateway یا ماژول‌های دیگر)
            await _eventBus.PublishAsync(new UserLoggedOutFromAllDevicesIntegrationEvent(userId.Value, DateTime.UtcNow), cancellationToken);
        }
    }

}


