using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Domain.Repositories
{
    public interface IUserTokenRepository
    {
        Task AddAsync(UserToken userToken, CancellationToken cancellationToken = default);
        Task UpdateAsync(UserToken userToken, CancellationToken cancellationToken = default);

        Task<UserToken?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<UserToken?> GetByTokenHashAsync(string tokenHash, string tokenType, CancellationToken cancellationToken = default);
        Task<UserToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
        Task RevokeActiveRefreshTokensBySessionAsync(UserId userId, string sessionId, string reason, CancellationToken cancellationToken = default);
        Task RevokeAllActiveRefreshTokensAsync(UserId userId, string reason, CancellationToken cancellationToken = default);
        Task<UserToken?> GetActiveRefreshTokenBySessionAsync(UserId userId, string sessionId, CancellationToken cancellationToken = default);
        Task<List<UserToken>> GetActiveTokensByUserIdAsync(UserId userId, string tokenType, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<UserToken>> GetActiveByUserIdAsync(UserId userId, CancellationToken cancellationToken);
        Task<UserToken?> GetActiveByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
        Task<IReadOnlyList<UserToken>> GetActiveBySessionIdAsync(string sessionId, CancellationToken cancellationToken);
        Task RevokeAllActiveByUserIdAsync(UserId userId, string reason, CancellationToken cancellationToken);
        Task<IReadOnlyList<UserToken>> GetActiveRefreshTokensByUserIdAsync(UserId userId, CancellationToken cancellationToken);



//

            //Task<UserToken?> GetActiveRefreshByHashAsync(string tokenHash, CancellationToken ct = default);
            //Task<UserToken?> GetActiveRefreshBySessionAsync(UserId userId, string sessionId, CancellationToken ct = default);
            //Task<IReadOnlyList<UserToken>> GetActiveRefreshByUserAsync(UserId userId, CancellationToken ct = default);

            //Task RevokeAllActiveRefreshByUserAsync(UserId userId, string reason, CancellationToken ct = default);
            //Task RevokeAllActiveRefreshBySessionAsync(UserId userId, string sessionId, string reason, CancellationToken ct = default);


    }

}
