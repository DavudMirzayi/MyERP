using Microsoft.Extensions.DependencyInjection;
using MyERP.BuildingBlocks.Application.Abstractions.Utilities;
using MyERP.Infrastructure.Shared.Utilites;

namespace MyERP.Infrastructure.Shared.DependencyInjection
{
    public static class SharedInfrastructureRegistration
    {
        public static IServiceCollection AddSharedInfrastructure(this IServiceCollection services)
        {
            services.AddSingleton<IGuidGenerator, GuidGenerator>();

            return services;
        }
    }
}
