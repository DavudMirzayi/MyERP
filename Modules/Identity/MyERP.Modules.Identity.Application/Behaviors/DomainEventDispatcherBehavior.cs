using MediatR;
using MyERP.BuildingBlocks.Application.DomainEventDispatcher;
using MyERP.BuildingBlocks.Application.Results;
using MyERP.BuildingBlocks.Domain.Primitives;

namespace MyERP.Modules.Identity.Application.Behaviors
{
    public sealed class DomainEventDispatcherBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly IDomainEventsAccessor _domainEventsAccessor;

        public DomainEventDispatcherBehavior(IDomainEventDispatcher dispatcher, IDomainEventsAccessor domainEventsAccessor)
        {
            _dispatcher = dispatcher;
            _domainEventsAccessor = domainEventsAccessor;
        }

        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();

            // فقط در صورت موفقیت‌آمیز بودن نتیجه، رویدادها را منتشر می‌کنیم
            if (response is Result result && result.IsFailure)
                return response;

            var domainEvents = _domainEventsAccessor.GetDomainEvents();

            if (domainEvents.Count > 0)
            {
                await _dispatcher.DispatchAsync(domainEvents, cancellationToken);
                _domainEventsAccessor.ClearDomainEvents();
            }

            return response;
        }
    }
}
