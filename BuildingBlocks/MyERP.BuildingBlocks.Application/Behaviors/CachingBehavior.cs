using MediatR;
using Microsoft.Extensions.Logging;
using MyERP.BuildingBlocks.Application.Abstractions.Caching;
using MyERP.BuildingBlocks.Application.Abstractions.Messaging;

namespace MyERP.BuildingBlocks.Application.Behaviors
{

    /// <summary>
    /// Pipeline Behavior برای کش کردن خودکار Query ها.
    /// فقط روی IQuery هایی که ICacheable را پیاده‌سازی کرده‌اند فعال می‌شود.
    /// </summary>
    public sealed class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        private readonly ICacheService _cacheService;
        private readonly ILogger<CachingBehavior<TRequest, TResponse>> _logger;

        public CachingBehavior(ICacheService cacheService, ILogger<CachingBehavior<TRequest, TResponse>> logger)
        {
            _cacheService = cacheService;
            _logger = logger;
        }

        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //public async Task<TResponse> Handle(TRequest request,RequestHandlerDelegate<TResponse> next,CancellationToken cancellationToken)
        //{
        //    // فقط Request هایی که ICacheable هستند کش می‌شوند
        //    if (request is not ICacheService cacheable)
        //        return await next();

        //    var cacheKey = cacheable.CacheKey;

        //    var cached = await _cacheService.GetAsync<TResponse>(cacheKey, cancellationToken);
        //    if (cached is not null)
        //    {
        //        _logger.LogDebug("Cache HIT: {CacheKey}", cacheKey);
        //        return cached;
        //    }

        //    _logger.LogDebug("Cache MISS: {CacheKey}", cacheKey);
        //    var response = await next();

        //    if (response is not null)
        //        await _cacheService.SetAsync(cacheKey, response, cacheable.Expiry);

        //    return response;

        //}
    }

}
