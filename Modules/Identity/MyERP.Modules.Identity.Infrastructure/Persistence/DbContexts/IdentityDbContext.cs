using Microsoft.EntityFrameworkCore;
using MyERP.Modules.Identity.Domain.Entities;

namespace MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts
{
    public sealed class IdentityDbContext : DbContext
    {
        public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<UserToken> UserTokens => Set<UserToken>();
        public DbSet<UserSession> UserSessions => Set<UserSession>();
        public DbSet<AuditLogEntry> AuditLogs => Set<AuditLogEntry>();
        public DbSet<UserLoginMethod> UserLoginMethods => Set<UserLoginMethod>();
        public DbSet<UserMFADevice> UserMFADevices => Set<UserMFADevice>();
        public DbSet<UserPasswordHistory> UserPasswordHistories => Set<UserPasswordHistory>();
        public DbSet<UserLogin> UserLogins => Set<UserLogin>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IdentityDbContext).Assembly);


        }
    }
}
