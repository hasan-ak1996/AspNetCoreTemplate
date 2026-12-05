using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Authorization.Permissions;
using AspNetCoreTemplate.Domain.Authorization.Permissions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Authorization
{
    public sealed class PermissionDataSeeder(
       AspNetCoreTemplateDbContext dbContext,
       PermissionDefinitionManager definitionManager)
       : IScopedDependency
    {
        public async Task SeedAsync(
            CancellationToken cancellationToken = default)
        {
            var definitions = definitionManager.GetAllPermissions();

            var existingPermissions = await dbContext.Permissions
                .IgnoreQueryFilters()
                .ToListAsync(cancellationToken);

            var permissionsByName = existingPermissions
                .ToDictionary(x => x.Name, StringComparer.Ordinal);

            foreach (var definition in definitions)
            {
                if (permissionsByName.TryGetValue(
                        definition.Name,
                        out var existing))
                {
                    existing.DisplayName = definition.DisplayName;
                    continue;
                }

                var permission = new Permission
                {
                    Name = definition.Name,
                    DisplayName = definition.DisplayName
                };

                dbContext.Permissions.Add(permission);
                permissionsByName.Add(permission.Name, permission);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
