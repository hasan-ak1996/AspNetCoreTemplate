using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Seed
{
    public sealed class DbSeeder(
        PermissionDataSeeder permissionDataSeeder)
        : IScopedDependency
    {
        public async Task SeedAsync(
            CancellationToken cancellationToken = default)
        {
            await permissionDataSeeder.SeedAsync(cancellationToken);
        }
    }
}
