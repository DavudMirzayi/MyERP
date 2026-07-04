using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Domain.Entities;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.Repositories
{
    public sealed class AuditLogRepository : IAuditLogRepository
    {
        private readonly IdentityDbContext _dbContext;

        public AuditLogRepository(IdentityDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(AuditLogEntry entry, CancellationToken cancellationToken = default)
        {
            await _dbContext.AuditLogs.AddAsync(entry, cancellationToken);
        }

        public async Task<AuditLogEntry?> GetByIdAsync(Guid auditLogId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.AuditLogs
                .FirstOrDefaultAsync(x => x.Id == auditLogId, cancellationToken);
        }

        public async Task<List<AuditLogEntry>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.AuditLogs.Where(x => x.UserId == userId).OrderByDescending(x => x.OccurredAtUtc).ToListAsync(cancellationToken);
        }

        public async Task<List<AuditLogEntry>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.AuditLogs.Where(x => x.TenantId == tenantId).OrderByDescending(x => x.OccurredAtUtc).ToListAsync(cancellationToken);
        }
    }

}
