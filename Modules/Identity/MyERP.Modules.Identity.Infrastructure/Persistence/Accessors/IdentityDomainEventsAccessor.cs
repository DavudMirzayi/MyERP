using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;

// جمع‌آوری رویداد از ChangeTracker
namespace MyERP.Modules.Identity.Infrastructure.Persistence.Accessors
{
    public sealed class IdentityDomainEventsAccessor : IDomainEventsAccessor
    {
        private readonly IdentityDbContext _context;

        public IdentityDomainEventsAccessor(IdentityDbContext context)
        {
            _context = context;
        }

        public IReadOnlyList<IDomainEvent> GetDomainEvents()
        {
            return _context.ChangeTracker
                .Entries<IHasDomainEvents>()
                .Select(e => e.Entity)
                .SelectMany(entity => entity.DomainEvents)
                .ToList();
        }

        public void ClearDomainEvents()
        {
            var entitiesWithEvents = _context.ChangeTracker
                .Entries<IHasDomainEvents>()
                .Select(e => e.Entity);

            foreach (var entity in entitiesWithEvents)
            {
                entity.ClearDomainEvents();
            }
        }
    }
}
