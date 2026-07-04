using MyERP.Modules.Identity.Domain.Entities;

namespace MyERP.Modules.Identity.Domain.Repositories
{
    public interface IAuditLogRepository
    {
        Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken = default);
    }

}
