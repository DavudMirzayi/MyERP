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

        public async Task<bool> IsUserActiveAsync(Guid userId, CancellationToken ct = default)
        {
            return await _dbContext.Users.AsNoTracking().AnyAsync(u => u.Id == UserId.Create(userId) && u.Status == UserStatus.Active, ct);
        }

        public async Task RevokeAllUserSessionsAsync(Guid userId, CancellationToken ct = default)
        {
            var domainUserId = UserId.Create(userId);

            var sessions = await _dbContext.UserSessions.Where(s => s.UserId == domainUserId).ToListAsync(ct);

            if (sessions.Count > 0)
            {
                _dbContext.UserSessions.RemoveRange(sessions);
                await _dbContext.SaveChangesAsync(ct);
            }

            await _eventBus.PublishAsync(new UserLoggedOutFromAllDevicesIntegrationEvent(userId, DateTime.UtcNow), ct);
        }

        public async Task RevokeAllUserSessionsAsync(UserId userId, CancellationToken cancellationToken = default)
        {
            var sessions = await _dbContext.UserSessions.Where(x => x.UserId == userId).ToListAsync(cancellationToken);

            var refreshTokens = await _dbContext.UserTokens.Where(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken).ToListAsync(cancellationToken);

            _dbContext.UserSessions.RemoveRange(sessions);
            _dbContext.UserTokens.RemoveRange(refreshTokens);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

}


