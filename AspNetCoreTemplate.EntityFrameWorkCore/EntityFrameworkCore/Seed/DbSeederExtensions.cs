using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Seed
{
    public static class DbSeederExtensions
    {
        public static async Task SeedDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
        {
            await using var scope = serviceProvider.CreateAsyncScope();

            var dbSeeder = scope.ServiceProvider
                .GetRequiredService<DbSeeder>();

            await dbSeeder.SeedAsync(cancellationToken);
        }

    }
}
