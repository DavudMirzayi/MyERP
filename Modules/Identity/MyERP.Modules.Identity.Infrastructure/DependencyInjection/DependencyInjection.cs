using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyERP.Modules.Identity.Application.Abstractions;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;
using MyERP.Modules.Identity.Infrastructure.Persistence.Repositories;
using MyERP.Modules.Identity.Infrastructure.UnitOfWork;

namespace MyERP.Modules.Identity.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IdentityDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnectionString")));
            services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
            services.AddScoped<IUserTokenRepository, UserTokenRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            return services;
        }
    }

}
