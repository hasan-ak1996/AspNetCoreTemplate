using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Authorization.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Authorization
{
    public sealed class PermissionGrantStore(
        AspNetCoreTemplateDbContext dbContext)
        : IPermissionGrantStore , IScopedDependency
    {
        public async Task<HashSet<string>> GetGrantedPermissionsAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            var permissionNames = await (
                from userRole in dbContext.UserRoles
                join rolePermission in dbContext.RolePermissions
                    on userRole.RoleId equals rolePermission.RoleId
                join permission in dbContext.Permissions
                    on rolePermission.PermissionId equals permission.Id
                where userRole.UserId == userId
                select permission.Name
            )
            .Distinct()
            .ToListAsync(cancellationToken);

            return permissionNames.ToHashSet(StringComparer.Ordinal);
        }
    }
}
