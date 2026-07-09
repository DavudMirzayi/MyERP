using MediatR;
using MyERP.BuildingBlocks.Application.DomainEventDispatcher;
using MyERP.BuildingBlocks.Domain.Primitives;


namespace MyERP.BuildingBlocks.Infrastructure.DomainEvents
{
    public sealed class DomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IMediator _mediator;

        public DomainEventDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default)
            => _mediator.Publish(domainEvent, cancellationToken);

        public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default)
        {
            foreach (var domainEvent in domainEvents)
            {
                await _mediator.Publish(domainEvent, cancellationToken);
            }
        }
    }

}
