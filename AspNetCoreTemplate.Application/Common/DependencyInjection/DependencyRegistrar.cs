using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Common.Application;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AspNetCoreTemplate.Application.Common.DependencyInjection;

public static class DependencyRegistrar
{
    //public static IServiceCollection AddAssemblyDependencies(
    //    this IServiceCollection services,
    //    params Assembly[] assemblies)
    //{
    //    foreach (var assembly in assemblies.Distinct())
    //    {
    //        RegisterAssembly(
    //            services,
    //            assembly);
    //    }

    //    return services;
    //}

    public static IServiceCollection AddAssemblyDependencies(
    this IServiceCollection services)
    {
        var assemblies = GetProjectAssemblies();

        foreach (var assembly in assemblies)
        {
            RegisterAssembly(services, assembly);
        }

        return services;
    }

    private static Assembly[] GetProjectAssemblies()
    {
        return AppDomain.CurrentDomain
            .GetAssemblies()
            .Where(assembly =>
                !assembly.IsDynamic
                && assembly.GetName().Name?
                    .StartsWith(
                        "AspNetCoreTemplate.",
                        StringComparison.Ordinal) == true)
            .Distinct()
            .ToArray();
    }

    private static void RegisterAssembly(
        IServiceCollection services,
        Assembly assembly)
    {
        var types = assembly
            .GetTypes()
            .Where(IsConcreteDependency);

        foreach (var implementationType in types)
        {
            var lifetime =
                GetLifetime(implementationType);

            var serviceTypes =
                GetServiceTypes(implementationType);

            foreach (var serviceType in serviceTypes)
            {
                Register(
                    services,
                    serviceType,
                    implementationType,
                    lifetime);
            }
        }
    }

    private static bool IsConcreteDependency(
        Type type)
    {
        return type.IsClass
            && !type.IsAbstract
            && !type.IsGenericTypeDefinition
            && typeof(IDependency)
                .IsAssignableFrom(type);
    }

    private static ServiceLifetime GetLifetime(
        Type implementationType)
    {
        var isTransient =
            typeof(ITransientDependency)
                .IsAssignableFrom(implementationType);

        var isScoped =
            typeof(IScopedDependency)
                .IsAssignableFrom(implementationType);

        var isSingleton =
            typeof(ISingletonDependency)
                .IsAssignableFrom(implementationType);

        var count =
            (isTransient ? 1 : 0)
            + (isScoped ? 1 : 0)
            + (isSingleton ? 1 : 0);

        if (count != 1)
        {
            throw new InvalidOperationException(
                $"Type '{implementationType.FullName}' " +
                "must implement exactly one dependency lifetime.");
        }

        if (isTransient)
        {
            return ServiceLifetime.Transient;
        }

        if (isScoped)
        {
            return ServiceLifetime.Scoped;
        }

        return ServiceLifetime.Singleton;
    }

    //private static IEnumerable<Type> GetServiceTypes(
    //    Type implementationType)
    //{
    //    return implementationType
    //        .GetInterfaces()
    //        .Where(x =>
    //            x != typeof(IDependency)
    //            && x != typeof(ITransientDependency)
    //            && x != typeof(IScopedDependency)
    //            && x != typeof(ISingletonDependency));
    //}

    private static IEnumerable<Type> GetServiceTypes(
    Type implementationType)
    {
        var serviceTypes = implementationType
            .GetInterfaces()
            .Where(x =>
                x != typeof(IDependency)
                && x != typeof(ITransientDependency)
                && x != typeof(IScopedDependency)
                && x != typeof(ISingletonDependency));

        var baseTypes = new List<Type>();

        for (var baseType = implementationType.BaseType;
             baseType is not null && baseType != typeof(object);
             baseType = baseType.BaseType)
        {
            if (baseType.IsAbstract)
            {
                baseTypes.Add(baseType);
            }
        }

        return serviceTypes
            .Concat(baseTypes)
            .Append(implementationType)
            .Distinct();
    }

    private static void Register(
    IServiceCollection services,
    Type serviceType,
    Type implementationType,
    ServiceLifetime lifetime)
    {
        if (serviceType == implementationType)
        {
            services.Add(
                new ServiceDescriptor(
                    implementationType,
                    serviceProvider =>
                    {
                        if (typeof(IApplicationService)
                            .IsAssignableFrom(implementationType))
                        {
                            return ApplicationServiceActivator.Create(
                                implementationType,
                                serviceProvider);
                        }

                        return ActivatorUtilities.CreateInstance(
                            serviceProvider,
                            implementationType);
                    },
                    lifetime));

            return;
        }

        services.Add(
            new ServiceDescriptor(
                serviceType,
                serviceProvider =>
                    serviceProvider.GetRequiredService(
                        implementationType),
                lifetime));
    }

    //private static void Register(
    //    IServiceCollection services,
    //    Type serviceType,
    //    Type implementationType,
    //    ServiceLifetime lifetime)
    //{
    //    services.Add(
    //        new ServiceDescriptor(
    //            serviceType,
    //            serviceProvider =>
    //            {
    //                if (typeof(IApplicationService)
    //                    .IsAssignableFrom(implementationType))
    //                {
    //                    return ApplicationServiceActivator.Create(
    //                        implementationType,
    //                        serviceProvider);
    //                }

    //                return ActivatorUtilities.CreateInstance(
    //                    serviceProvider,
    //                    implementationType);
    //            },
    //            lifetime));
    //}
}