using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Application.Features.Authentication.Tokens;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Enums;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Domain.ValueObjects;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Repositories
{
    internal sealed class UserTokenRepository : IUserTokenRepository
    {
        private readonly IdentityDbContext _context;

        public async Task<UserToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.UserTokens.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public UserTokenRepository(IdentityDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserToken userToken, CancellationToken cancellationToken = default)
        {
            await _context.UserTokens.AddAsync(userToken, cancellationToken);
        }

        public Task UpdateAsync(UserToken userToken, CancellationToken cancellationToken = default)
        {
            _context.UserTokens.Update(userToken);
            return Task.CompletedTask;
        }

        public Task<UserToken?> GetByTokenHashAsync(string tokenHash, string tokenType, CancellationToken cancellationToken = default)
        {
            return _context.UserTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash && x.TokenType == UserTokenType.RefreshToken, cancellationToken);
        }

        public Task<UserToken?> GetActiveRefreshTokenBySessionAsync(UserId userId, string sessionId, CancellationToken cancellationToken = default)
        {
            return _context.UserTokens.FirstOrDefaultAsync(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken &&
                         x.SessionId == sessionId && x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow, cancellationToken);
        }


        public async Task RevokeActiveRefreshTokensBySessionAsync(UserId userId, string sessionId, string reason, CancellationToken cancellationToken = default)
        {
            var tokens = await _context.UserTokens
                .Where(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken && x.SessionId == sessionId &&
                    x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow).ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.Revoke(reason, DateTime.UtcNow);
            }
        }

        public async Task RevokeAllActiveRefreshTokensAsync(UserId userId, string reason, CancellationToken cancellationToken = default)
        {
            var tokens = await _context.UserTokens .Where(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken &&
                    x.RevokedAtUtc == null && x.ExpiresAtUtc > DateTime.UtcNow).ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.Revoke(reason, DateTime.UtcNow);
            }
        }


        public async Task<List<UserToken>> GetActiveTokensByUserIdAsync(UserId userId, string tokenType, CancellationToken cancellationToken = default)
        {
            return await _context.UserTokens.Where(t => t.UserId == userId && t.TokenType == UserTokenType.RefreshToken && t.RevokedAtUtc == null &&
                            t.ExpiresAtUtc > DateTime.UtcNow).ToListAsync(cancellationToken);
        }

        public async Task RevokeAllActiveByUserIdAsync(UserId userId, string reason, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            var tokens = await _context.UserTokens.Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > utcNow).ToListAsync(cancellationToken);

            foreach (var token in tokens)
            {
                token.Revoke(reason, DateTime.UtcNow);
            }
        }

        public async Task<IReadOnlyList<UserToken>> GetActiveRefreshTokensByUserIdAsync(UserId userId, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            return await _context.UserTokens.Where(x => x.UserId == userId && x.TokenType == UserTokenType.RefreshToken &&
                    x.RevokedAtUtc == null && x.ExpiresAtUtc > utcNow).ToListAsync(cancellationToken);
        }

        public async Task<UserToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
        {
            return await _context.UserTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
        }

        public async Task<IReadOnlyList<UserToken>> GetActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            return await _context.UserTokens.Where(x => x.UserId == userId && x.RevokedAtUtc == null && x.ExpiresAtUtc > utcNow).ToListAsync(cancellationToken);
        }

        public async Task<UserToken?> GetActiveByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            return await _context.UserTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash &&  x.RevokedAtUtc == null && x.ExpiresAtUtc > utcNow, cancellationToken);
        }

        public async Task<IReadOnlyList<UserToken>> GetActiveBySessionIdAsync(string sessionId, CancellationToken cancellationToken)
        {
            var utcNow = DateTime.UtcNow;

            return await _context.UserTokens.Where(x => x.SessionId == sessionId && x.RevokedAtUtc == null && x.ExpiresAtUtc > utcNow).ToListAsync(cancellationToken);
        }
    }

    //public sealed class UserTokenRepository : IUserTokenRepository
    //{
    //    private readonly IdentityDbContext _dbContext;

    //    public UserTokenRepository(IdentityDbContext dbContext)
    //    {
    //        _dbContext = dbContext;
    //    }

    //    public async Task<UserToken?> GetByIdAsync(Guid tokenId, CancellationToken cancellationToken = default)
    //    {
    //        return await _dbContext.UserTokens.FirstOrDefaultAsync(x => x.Id == tokenId, cancellationToken);
    //    }

    //    public async Task<UserToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    //    {
    //        return await _dbContext.UserTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    //    }

    //    public async Task<UserToken?> GetActiveByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    //    {
    //        var now = DateTime.UtcNow;

    //        return await _dbContext.UserTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash && !x.IsRevoked && x.ExpiresAtUtc > now, cancellationToken);
    //    }

    //    public async Task<List<UserToken>> GetActiveTokensByUserIdAsync(UserId userId, CancellationToken cancellationToken = default)
    //    {
    //        var now = DateTime.UtcNow;

    //        return await _dbContext.UserTokens.Where(x => x.UserId == userId && !x.IsRevoked && x.ExpiresAtUtc > now).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(cancellationToken);
    //    }

    //    public async Task AddAsync(UserToken userToken, CancellationToken cancellationToken = default)
    //    {
    //        await _dbContext.UserTokens.AddAsync(userToken, cancellationToken);
    //    }

    //    public Task UpdateAsync(UserToken userToken, CancellationToken cancellationToken = default)
    //    {
    //        _dbContext.UserTokens.Update(userToken);
    //        return Task.CompletedTask;
    //    }

    //    public async Task RevokeAsync(Guid tokenId, string? reason = null, CancellationToken cancellationToken = default)
    //    {
    //        var token = await _dbContext.UserTokens
    //            .FirstOrDefaultAsync(x => x.Id == tokenId, cancellationToken);

    //        if (token is null)
    //        {
    //            return;
    //        }

    //        token.Revoke(reason);
    //    }

    //    public async Task RevokeByTokenHashAsync(string tokenHash, string? reason = null, CancellationToken cancellationToken = default)
    //    {
    //        var token = await _dbContext.UserTokens
    //            .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    //        if (token is null)
    //        {
    //            return;
    //        }

    //        token.Revoke(reason);
    //    }

    //    public async Task RevokeAllActiveByUserIdAsync(UserId userId, string? reason = null, CancellationToken cancellationToken = default)
    //    {
    //        var now = DateTime.UtcNow;

    //        var tokens = await _dbContext.UserTokens
    //            .Where(x => x.UserId == userId && !x.IsRevoked && x.ExpiresAtUtc > now)
    //            .ToListAsync(cancellationToken);

    //        foreach (var token in tokens)
    //        {
    //            token.Revoke(reason);
    //        }
    //    }

    //    public async Task<bool> ExistsActiveTokenAsync(Guid userId, string tokenHash, CancellationToken cancellationToken = default)
    //    {
    //        var now = DateTime.UtcNow;

    //        return await _dbContext.UserTokens.AnyAsync(x => x.UserId == userId && x.TokenHash == tokenHash && !x.IsRevoked && x.ExpiresAtUtc > now, cancellationToken);
    //    }


    //}

}
