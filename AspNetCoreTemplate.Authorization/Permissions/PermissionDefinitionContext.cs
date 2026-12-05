using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    internal sealed class PermissionDefinitionContext
        : IPermissionDefinitionContext
    {
        private readonly Dictionary<
            string,
            PermissionDefinition> _permissions =
            new(StringComparer.Ordinal);

        public PermissionDefinition CreatePermission(
            string name,
            string? displayName = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Permission name cannot be empty.",
                    nameof(name));
            }

            if (_permissions.ContainsKey(name))
            {
                throw new InvalidOperationException(
                    $"Permission '{name}' is already defined.");
            }

            var permission = 
                new PermissionDefinition(name, displayName);

            _permissions.Add(
                name,
                permission);

            return permission;
        }

        public PermissionDefinition? GetPermissionOrNull(
            string name)
        {
            return _permissions.TryGetValue(
                name,
                out var permission)
                ? permission
                : null;
        }

        public IReadOnlyList<PermissionDefinition>
            GetPermissions()
        {
            return _permissions.Values.ToList();
        }
    }
}
