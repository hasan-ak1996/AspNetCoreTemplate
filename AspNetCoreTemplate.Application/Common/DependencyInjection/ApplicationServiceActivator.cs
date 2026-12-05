using AspNetCoreTemplate.Application.Contract.Uow;
using AutoMapper;
using Microsoft.Extensions.DependencyInjection;

namespace AspNetCoreTemplate.Application.Common.DependencyInjection;

internal static class ApplicationServiceActivator
{
    public static object Create(
        Type implementationType,
        IServiceProvider serviceProvider)
    {
        var service = ActivatorUtilities.CreateInstance(
            serviceProvider,
            implementationType);

        if (service is ApplicationService applicationService)
        {
            applicationService.Initialize(
                serviceProvider.GetRequiredService<IMapper>(),
                serviceProvider.GetRequiredService<IUnitOfWork>());
        }

        return service;
    }
}