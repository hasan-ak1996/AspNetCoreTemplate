using AspNetCoreTemplate.Application.Contract.Authorization;
using AspNetCoreTemplate.Authorization.Abstractions;
using AspNetCoreTemplate.Authorization.Permissions;
using AspNetCoreTemplate.Authorization.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection
            AddAspNetCoreTemplateAuthorization(
                this IServiceCollection services)
        {
            services.AddAuthorization();


            services.AddSingleton<
                PermissionDefinitionManager>();

            services.AddScoped<
                IPermissionChecker,
                PermissionChecker>();

            services.AddScoped<
          IPermissionCache,
          PermissionCache>();

            services.AddSingleton<
                IAuthorizationPolicyProvider,
                PermissionAuthorizationPolicyProvider>();

            services.AddScoped<
                IAuthorizationHandler,
                PermissionAuthorizationHandler>();

            return services;
        }
    }
}
