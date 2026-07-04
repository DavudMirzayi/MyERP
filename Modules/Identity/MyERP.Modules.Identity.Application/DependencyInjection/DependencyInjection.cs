using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyERP.BuildingBlocks.Application.Behaviors;
using MyERP.Modules.Identity.Application.Features.Authentication.Options;

namespace MyERP.Modules.Identity.Application.DependencyInjections
{

    /// <summary>
    /// کلاس Extension برای ثبت سرویس‌های لایه Application ماژول Identity.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// سرویس‌ها و تنظیمات لایه Application ماژول Identity را در DI Container ثبت می‌کند.
        /// </summary>
        /// <param name="services">مجموعه سرویس‌های برنامه.</param>
        /// <param name="configuration">تنظیمات برنامه.</param>
        /// <returns>همان IServiceCollection برای Chain کردن متدها.</returns>
        public static IServiceCollection AddIdentityApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<IdentitySecurityOptions>(configuration.GetSection(IdentitySecurityOptions.SectionName));
            services.Configure<PasswordPolicyOptions>(configuration.GetSection(PasswordPolicyOptions.SectionName));
            services.AddMediatR(cfg =>cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }

}

//{
//    "PasswordPolicy": {
//        "RequiredLength": 8,
//    "RequireDigit": true,
//    "RequireLowercase": true,
//    "RequireUppercase": true,
//    "RequireNonAlphanumeric": true,
//    "RequiredUniqueChars": 4
//    }
//}

