using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyERP.Infrastructure.Shared.BackgroundJobs;
using System.Reflection;


namespace MyERP.BuildingBlocks.Infrastructure.DependencyInjections
{

    public static class DependencyInjection
    {
        public static IServiceCollection AddBuildingBlocksInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddRedisCache(configuration);
            services.AddHangfireJobs(configuration);
            // Hangfire و MassTransit در مراحل بعد اضافه می‌شوند
            return services;
        }

        private static IServiceCollection AddRedisCache(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            //var redisOptions = configuration
            //    .GetSection(RedisCacheOptions.SectionName)
            //    .Get<Microsoft.Extensions.Caching.StackExchangeRedis.RedisCacheOptions>()
            //    ?? throw new InvalidOperationException("تنظیمات Redis یافت نشد.");

            //services.Configure<RedisCacheOptions>(
            //    configuration.GetSection(RedisCacheOptions.SectionName));

            // IConnectionMultiplexer به صورت Singleton (توصیه StackExchange.Redis)
            //services.AddSingleton<IConnectionMultiplexer>(
            //    ConnectionMultiplexer.Connect(redisOptions.ConnectionString));

            // services.AddSingleton<ICacheService, RedisCacheService>();

            return services;
        }


        private static IServiceCollection AddHangfireJobs(
    this IServiceCollection services,
    IConfiguration configuration)
        {
            var options = configuration
                .GetSection(HangfireOptions.SectionName)
                .Get<HangfireOptions>()
                ?? throw new InvalidOperationException("تنظیمات Hangfire یافت نشد.");

            //services.AddHangfire(config => config
            //    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            //    .UseSimpleAssemblyNameTypeSerializer()
            //    .UseRecommendedSerializerSettings()
            //    .UseSqlServerStorage(options.ConnectionString, new SqlServerStorageOptions
            //    {
            //        SchemaName = options.SchemaName,
            //        CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            //        SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            //        QueuePollInterval = TimeSpan.Zero,
            //        UseRecommendedIsolationLevel = true,
            //        DisableGlobalLocks = true
            //    }));

            //services.AddHangfireServer(serverOptions =>
            //    serverOptions.WorkerCount = options.WorkerCount);

            //services.AddScoped<IBackgroundJobService, HangfireBackgroundJobService>();
            return services;
        }

        // MyERP.BuildingBlocks.Infrastructure/DependencyInjection.cs

        public static IServiceCollection AddBuildingBlocksInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
            params Assembly[] consumerAssemblies)
        {
            services.AddRedisCache(configuration);
            services.AddHangfireJobs(configuration);
            //  services.AddMessageBus(configuration, consumerAssemblies);
            return services;
        }

    }

}
