using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MyERP.BuildingBlocks.Application.Abstractions.Clock;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Domain.Abstractions;
using MyERP.BuildingBlocks.Domain.Primitives;


namespace MyERP.BuildingBlocks.Infrastructure.Persistence.DbContexts
{

    /// <summary>
    /// DbContext پایه برای تمام ماژول‌های ERP.
    /// مسئولیت‌ها:
    /// - اعمال خودکار Audit Fields (CreatedAt, UpdatedBy, ...)
    /// - اعمال خودکار Soft Delete
    /// - Dispatch کردن Domain Events پس از SaveChanges
    /// - پشتیبانی از Multi-tenancy از طریق Global Query Filter
    /// </summary>
    public abstract class BaseDbContext : DbContext
    {
        private readonly ICurrentUser _currentUserService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IPublisher _publisher;

        protected BaseDbContext(DbContextOptions options, ICurrentUser currentUserService, IDateTimeProvider dateTimeProvider, IPublisher publisher)
            : base(options)
        {
            _currentUserService = currentUserService;
            _dateTimeProvider = dateTimeProvider;
            _publisher = publisher;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // اعمال Audit و Soft Delete قبل از ذخیره
            ApplyAuditInfo();

            // جمع‌آوری Domain Events قبل از SaveChanges (چون بعد از آن Clear می‌شوند)
            var domainEvents = ChangeTracker
                .Entries<AggregateRoot<Guid>>()
                .SelectMany(e => e.Entity.DomainEvents)
                .ToList();

            foreach (var entry in ChangeTracker.Entries<AggregateRoot<Guid>>())
                entry.Entity.ClearDomainEvents();

            var result = await base.SaveChangesAsync(cancellationToken);

            // Dispatch Domain Events بعد از Commit موفق
            foreach (var domainEvent in domainEvents)
                await _publisher.Publish(domainEvent, cancellationToken);

            return result;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Global Query Filter برای Soft Delete
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .HasQueryFilter(BuildSoftDeleteFilter(entityType.ClrType));
                }
            }
        }

        // ساخت Expression فیلتر Soft Delete به صورت داینامیک
        private static System.Linq.Expressions.LambdaExpression BuildSoftDeleteFilter(Type type)
        {
            var param = System.Linq.Expressions.Expression.Parameter(type, "e");
            var prop = System.Linq.Expressions.Expression.Property(param, nameof(ISoftDeletable.IsDeleted));
            var condition = System.Linq.Expressions.Expression.Equal(prop, System.Linq.Expressions.Expression.Constant(false));
            return System.Linq.Expressions.Expression.Lambda(condition, param);
        }

        private void ApplyAuditInfo()
        {
            var now = _dateTimeProvider.UtcNow;
            var userId = _currentUserService.UserId;

            foreach (var entry in ChangeTracker.Entries())
            {
                switch (entry.State)
                {
                    case EntityState.Added when entry.Entity is IAuditable auditable:
                        auditable.CreatedAtUtc = now;
                        auditable.CreatedBy = userId;
                        auditable.UpdatedAtUtc = now;
                        auditable.UpdatedBy = userId;
                        break;

                    case EntityState.Modified when entry.Entity is IAuditable auditable:
                        auditable.UpdatedAtUtc = now;
                        auditable.UpdatedBy = userId;
                        break;

                    case EntityState.Deleted when entry.Entity is ISoftDeletable softDeletable:
                        // تبدیل Delete واقعی به Soft Delete
                        entry.State = EntityState.Modified;
                        softDeletable.IsDeleted = true;
                        softDeletable.DeletedAtUtc = now;
                        softDeletable.DeletedBy = userId;
                        break;
                }
            }
        }
    }

}
