using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    public interface IPermissionDefinitionContext
    {
        PermissionDefinition CreatePermission(
            string name,
            string? displayName = null);

        PermissionDefinition? GetPermissionOrNull(string name);

        IReadOnlyList<PermissionDefinition>
            GetPermissions();
    }
}
