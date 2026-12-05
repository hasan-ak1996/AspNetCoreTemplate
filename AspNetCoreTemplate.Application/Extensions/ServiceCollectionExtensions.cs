
using AspNetCoreTemplate.Application.Common.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection
              AddAspNetCoreTemplateApplication(
                  this IServiceCollection services)
        {
            var assembly =
                typeof(ServiceCollectionExtensions).Assembly;

            services.AddAssemblyDependencies();

            services.AddAutoMapper(
                config =>
                {
                    config.AddMaps(assembly);
                });

            return services;
        }
    }
}
