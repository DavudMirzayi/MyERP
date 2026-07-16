namespace MyERP.BuildingBlocks.Domain.Primitives
{
    public abstract class AggregateRoot<TId> : Entity<TId>, IHasDomainEvents where TId : notnull
    {
        private readonly List<IDomainEvent> _domainEvents = [];
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        #region Ctor

        protected AggregateRoot() { }

        protected AggregateRoot(TId id) : base(id) { }

        #endregion

        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            ArgumentNullException.ThrowIfNull(domainEvent);
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
