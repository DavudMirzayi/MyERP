using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MyERP.Infrastructure.Shared.Messaging
{

    public static class MessagingExtensions
    {
        /// <summary>
        /// ثبت MassTransit + RabbitMQ.
        /// assemblies: آرایه‌ای از Assembly‌هایی که Consumer دارند.
        /// </summary>
        //public static IServiceCollection AddMessageBus(
        //    this IServiceCollection services,
        //    IConfiguration configuration,
        //    params Assembly[] consumerAssemblies)
        //{
        //    var options = configuration
        //        .GetSection(MessageBusOptions.SectionName)
        //        .Get<MessageBusOptions>()
        //        ?? throw new InvalidOperationException("تنظیمات MessageBus یافت نشد.");

        //    services.AddMassTransit(bus =>
        //    {
        //        // ثبت خودکار همه Consumer‌ها از Assembly‌های داده‌شده
        //        foreach (var assembly in consumerAssemblies)
        //            bus.AddConsumers(assembly);

        //        //bus.UsingRabbitMq((context, cfg) =>
        //        //{
        //        //    cfg.Host(options.Host, options.Port, options.VirtualHost, h =>
        //        //    {
        //        //        h.Username(options.Username);
        //        //        h.Password(options.Password);
        //        //    });

        //        //    // Retry Policy: تلاش مجدد با فاصله‌ی افزایشی
        //        //    cfg.UseMessageRetry(retry =>
        //        //        retry.Incremental(
        //        //            retryLimit: options.RetryCount,
        //        //            initialInterval: TimeSpan.FromSeconds(options.RetryIntervalSeconds),
        //        //            intervalIncrement: TimeSpan.FromSeconds(options.RetryIntervalSeconds)));

        //        //    // Circuit Breaker: جلوگیری از فشار بیش از حد روی سرویس‌های ناپایدار
        //        //    cfg.UseCircuitBreaker(cb =>
        //        //    {
        //        //        cb.TrackingPeriod = TimeSpan.FromMinutes(1);
        //        //        cb.TripThreshold = 15;
        //        //        cb.ActiveThreshold = 10;
        //        //        cb.ResetInterval = TimeSpan.FromMinutes(5);
        //        //    });

        //        //    // نام‌گذاری Queue بر اساس نام سرویس
        //        //    cfg.ConfigureEndpoints(context,
        //        //        new KebabCaseEndpointNameFormatter(options.ServiceName, false));
        //        //});
        //    });

        //    services.AddScoped<IEventBus, MassTransitEventBus>();
        //    return services;
        //}
    }

}
