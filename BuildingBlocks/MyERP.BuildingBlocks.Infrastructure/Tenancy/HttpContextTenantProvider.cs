using Microsoft.AspNetCore.Http;
using MyERP.BuildingBlocks.Application.Abstractions.Tenancy;

namespace MyERP.BuildingBlocks.Infrastructure.Tenancy
{
    public sealed class HttpContextTenantProvider : ITenantProvider
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpContextTenantProvider(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid TenantId
        {
            get
            {
                var value = _httpContextAccessor
                    .HttpContext?
                    .Items["TenantId"];

                return value is Guid id ? id : Guid.Empty;
            }
        }

        public bool HasTenant => TenantId != Guid.Empty;

        public Guid GetCurrentTenantId()
        {
            throw new NotImplementedException();
        }

        public Guid? GetCurrentTenantIdOrDefault()
        {
            throw new NotImplementedException();
        }

        public Task<Guid?> ResolveTenantFromUserIdentifierAsync(string userIdentifier, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
