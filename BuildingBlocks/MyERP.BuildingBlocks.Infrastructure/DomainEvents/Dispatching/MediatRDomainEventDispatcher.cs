using MediatR;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Infrastructure.DomainEvents.Dispatching
{
	public class MediatRDomainEventDispatcher : IDomainEventDispatcher
	{
		private readonly IMediator _mediator;

		public MediatRDomainEventDispatcher(IMediator mediator)
		{
			_mediator = mediator;
		}

		public Task Dispatch(IDomainEvent domainEvent)
		{
			return _mediator.Publish(domainEvent);
		}
	}

}
