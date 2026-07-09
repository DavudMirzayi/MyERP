using Microsoft.EntityFrameworkCore;
using MyERP.BuildingBlocks.Application.Abstractions.Identity;
using MyERP.BuildingBlocks.Application.DomainEventDispatcher;
using MyERP.BuildingBlocks.Domain.Abstractions;


namespace MyERP.BuildingBlocks.Infrastructure.Persistence.DbContexts
{
    public abstract class AppDbContextBase : DbContext
    {
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly ICurrentUser _currentUser;

        protected AppDbContextBase(DbContextOptions options, IDomainEventDispatcher dispatcher, ICurrentUser currentUser) : base(options)
        {
            _dispatcher = dispatcher;
            _currentUser = currentUser;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditInformation();

            var result = await base.SaveChangesAsync(cancellationToken);

            //	await DispatchDomainEventsAsync();

            return result;
        }

        private void ApplyAuditInformation()
        {
            var entries = this.ChangeTracker.Entries<IAuditable>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAtUtc = DateTime.UtcNow;
                    entry.Entity.CreatedBy = _currentUser.UserId;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
                    entry.Entity.UpdatedBy = _currentUser.UserId;
                }
            }
        }

        //private async Task DispatchDomainEventsAsync()
        //{
        //	var entityEntries = this.ChangeTracker.Entries<Entity>().Where(x => x.Entity.DomainEvents.Any()).ToList();

        //	var domainEvents = entityEntries
        //		.SelectMany(x => x.Entity.DomainEvents)
        //		.ToList();

        //	foreach (var entityEntry in entityEntries)
        //	{
        //		entityEntry.Entity.ClearDomainEvents();
        //	}

        //	foreach (var domainEvent in domainEvents)
        //	{
        //		await _dispatcher.Dispatch(domainEvent);
        //	}
        //}
    }

}
