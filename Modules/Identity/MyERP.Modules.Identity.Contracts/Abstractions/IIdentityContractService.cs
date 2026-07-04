namespace MyERP.Modules.Identity.Contracts.Abstractions
{
    public interface IIdentityContractService
    {
        Task RevokeAllUserSessionsAsync(Guid userId, CancellationToken ct = default);
        Task<bool> IsUserActiveAsync(Guid userId, CancellationToken ct = default);
    }
}
