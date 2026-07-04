using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.BuildingBlocks.Infrastructure.DomainEvents.Dispatching
{
	public interface IDomainEventDispatcher
	{
		Task Dispatch(IDomainEvent domainEvent);
	}

}
