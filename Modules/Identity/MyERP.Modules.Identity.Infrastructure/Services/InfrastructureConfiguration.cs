using Microsoft.Extensions.DependencyInjection;
using MyERP.Modules.Identity.Contracts.Abstractions;

namespace MyERP.Modules.Identity.Infrastructure.Services
{
    public static class InfrastructureConfiguration
    {
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
        {
            // اینجا IdentityContractService را به عنوان پیاده‌ساز اینترفیس معرفی می‌کنیم
            services.AddScoped<IIdentityContractService, IdentityContractService>();

            // سایر سرویس‌های دیتابیس و ...
            return services;
        }
    }
}
