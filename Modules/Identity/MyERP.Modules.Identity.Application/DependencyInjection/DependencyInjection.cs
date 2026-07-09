using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyERP.BuildingBlocks.Application.Behaviors;
using MyERP.Modules.Identity.Application.Features.Authentication.Options;
using FluentValidation;

namespace MyERP.Modules.Identity.Application.DependencyInjections
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddIdentityApplication(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<IdentitySecurityOptions>(configuration.GetSection(IdentitySecurityOptions.SectionName));
            services.Configure<PasswordPolicyOptions>(configuration.GetSection(PasswordPolicyOptions.SectionName));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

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

