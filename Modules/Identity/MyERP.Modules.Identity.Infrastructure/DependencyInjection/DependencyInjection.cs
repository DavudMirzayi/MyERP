using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyERP.BuildingBlocks.Application.Abstractions.UnitOfWork;
using MyERP.BuildingBlocks.Application.Behaviors;
using MyERP.BuildingBlocks.Application.DomainEventDispatcher;
using MyERP.BuildingBlocks.Domain.Primitives;
using MyERP.BuildingBlocks.Infrastructure.DomainEvents;
using MyERP.Modules.Identity.Application.Features.Users.GetUserStatus;
using MyERP.Modules.Identity.Application.Features.Users.IsUserActive;
using MyERP.Modules.Identity.Contracts.Abstractions;
using MyERP.Modules.Identity.Domain.Repositories;
using MyERP.Modules.Identity.Infrastructure.Persistence.Accessors;
using MyERP.Modules.Identity.Infrastructure.Persistence.DbContexts;
using MyERP.Modules.Identity.Infrastructure.Persistence.ReadServices;
using MyERP.Modules.Identity.Infrastructure.Persistence.Repositories;
using MyERP.Modules.Identity.Infrastructure.Services;
using MyERP.Modules.Identity.Infrastructure.UnitOfWork;

namespace MyERP.Modules.Identity.Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<IdentityDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnectionString")));

            services.AddScoped<IUnitOfWork, IdentityUnitOfWork>();
            services.AddScoped<IDomainEventsAccessor, IdentityDomainEventsAccessor>();
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(DomainEventDispatcherBehavior<,>));

            // Repositories
            services.AddScoped<IUserTokenRepository, UserTokenRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();

            services.AddScoped<IUserAccessService, IdentityAccessService>();

            services.AddScoped<IIsUserActiveReadService, UserStatusReadService>();
            services.AddScoped<IGetUserStatusReadService, UserStatusReadService>();


            return services;
        }
    }

}
