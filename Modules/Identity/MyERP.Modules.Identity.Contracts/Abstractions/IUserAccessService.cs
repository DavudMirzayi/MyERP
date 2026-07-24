using MyERP.Modules.Identity.Domain.ValueObjects;

namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IUserAccessService
    {
        Task RevokeAllUserSessionsAsync(UserId userId, CancellationToken cancellationToken = default);
    }
}
