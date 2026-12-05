using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    public sealed class PermissionDefinitionManager : ISingletonDependency
    {
        private readonly IReadOnlyList<PermissionDefinition> _permissions;

        public PermissionDefinitionManager(
            AuthorizationProvider provider)
        {
            var context = new PermissionDefinitionContext();

            provider.SetPermissions(context);

            _permissions = context.GetPermissions();
        }


        public IReadOnlyList<PermissionDefinition> GetAllPermissions()
        {
            var result = new List<PermissionDefinition>();

            AddPermissions(_permissions, result);

            return result;
        }

        private static void AddPermissions(
            IEnumerable<PermissionDefinition> permissions,
            ICollection<PermissionDefinition> result)
        {
            foreach (var permission in permissions)
            {
                result.Add(permission);
                AddPermissions(permission.Children, result);
            }
        }

        public IReadOnlyList<PermissionDefinition> GetPermissions()
        {
            return _permissions;
        }

        public PermissionDefinition? GetPermissionOrNull(
            string name)
        {
            return FindPermission(_permissions, name);
        }

        private static PermissionDefinition? FindPermission(
            IEnumerable<PermissionDefinition> permissions,
            string name)
        {
            foreach (var permission in permissions)
            {
                if (string.Equals(
                        permission.Name,
                        name,
                        StringComparison.Ordinal))
                {
                    return permission;
                }

                var child = FindPermission(
                    permission.Children,
                    name);

                if (child is not null)
                {
                    return child;
                }
            }

            return null;
        }
    }
}
