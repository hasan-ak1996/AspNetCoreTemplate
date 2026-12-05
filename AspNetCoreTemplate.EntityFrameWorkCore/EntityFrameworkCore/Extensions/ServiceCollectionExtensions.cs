using AspNetCoreTemplate.Application.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Uow;
using AspNetCoreTemplate.Domain.Repositories;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Uow;
using AspNetCoreTemplate.EntityFrameWorkCore.EntityFrameworkCore.Interceptors;
using AspNetCoreTemplate.EntityFrameWorkCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection
            AddAspNetCoreTemplateEntityFrameworkCore(
                this IServiceCollection services,
                string connectionString)
        {
            services.AddDbContext<AspNetCoreTemplateDbContext>(
                (sp, options) =>
                {
                    options.UseSqlServer(connectionString);

                    options.AddInterceptors(
                        sp.GetRequiredService<
                            AuditingSaveChangesInterceptor>());
                });

            services.AddScoped(
                typeof(IRepositoryBase<,>),
                typeof(RepositoryBase<,>));

            //services.AddAssemblyDependencies(
            //    typeof(ServiceCollectionExtensions).Assembly);

            services.AddScoped<
           IUnitOfWork,
           UnitOfWork>();

            services.AddScoped<
                AuditingSaveChangesInterceptor>();

            return services;
        }
    }
}
