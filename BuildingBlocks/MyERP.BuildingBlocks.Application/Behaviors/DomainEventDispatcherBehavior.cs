using MediatR;
using MyERP.BuildingBlocks.Application.DomainEventDispatcher;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;

//انتشار خودکار رویدادها
namespace MyERP.BuildingBlocks.Application.Behaviors
{
    public sealed class DomainEventDispatcherBehavior<TRequest, TResponse>
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IDomainEventDispatcher _domainEventDispatcher;
        private readonly IDomainEventsAccessor _domainEventsAccessor;

        public DomainEventDispatcherBehavior(IDomainEventDispatcher domainEventDispatcher, IDomainEventsAccessor domainEventsAccessor)
        {
            _domainEventDispatcher = domainEventDispatcher;
            _domainEventsAccessor = domainEventsAccessor;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var response = await next();

            // فقط در صورت موفقیت‌آمیز بودن عملیات، رویدادها منتشر شوند
            if (response is Result result && result.IsFailure)
                return response;

            var domainEvents = _domainEventsAccessor.GetDomainEvents();

            if (domainEvents.Count > 0)
            {
                await _domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);
                _domainEventsAccessor.ClearDomainEvents();
            }

            return response;
        }
    }
}
