using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    public class PermissionDefinition
    {
        private readonly List<PermissionDefinition> _children = [];

        public string Name { get; }
        public string? DisplayName { get; }
        public IReadOnlyList<PermissionDefinition> Children =>
            _children;

        public PermissionDefinition(string name,
            string? displayName = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Permission name cannot be empty.",
                    nameof(name));
            }

            Name = name;
            DisplayName = displayName;
        }

        public PermissionDefinition CreateChildPermission(
            string name,
            string? displayName = null)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Permission name cannot be empty.",
                    nameof(name));
            }

            if (_children.Any(x =>
                    string.Equals(
                        x.Name,
                        name,
                        StringComparison.Ordinal)))
            {
                throw new InvalidOperationException(
                    $"Permission '{name}' is already defined as a child permission of '{Name}'.");
            }
            var child = new PermissionDefinition(name, displayName);

            _children.Add(child);

            return child;
        }
    }
}
