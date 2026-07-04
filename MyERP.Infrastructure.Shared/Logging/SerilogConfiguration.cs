namespace MyERP.Infrastructure.Shared.Logging
{
    /// <summary>تنظیمات Serilog برای کل پروژه</summary>
    //public static class SerilogConfiguration
    //{
    //    /// <summary>
    //    /// Serilog را با تنظیمات استاندارد ERP راه‌اندازی می‌کند.
    //    /// لاگ‌ها هم در Console و هم در فایل ذخیره می‌شوند.
    //    /// </summary>
    //    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
    //    {
    //        builder.Host.UseSerilog((context, services, config) =>
    //        {
    //            config
    //                .MinimumLevel.Information()
    //                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    //                .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    //                .Enrich.FromLogContext()
    //                .Enrich.WithMachineName()
    //                .Enrich.WithThreadId()
    //                .WriteTo.Console(
    //                    outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}")
    //                .WriteTo.File(
    //                    path: "logs/myerp-.log",
    //                    rollingInterval: RollingInterval.Day,
    //                    retainedFileCountLimit: 30,
    //                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}");
    //        });

    //        return builder;
    //    }
    //}
}
