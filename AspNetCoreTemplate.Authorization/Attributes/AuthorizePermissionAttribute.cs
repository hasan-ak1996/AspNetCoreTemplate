using System;
using System.Collections.Generic;
using System.Text;
using AspNetCoreTemplate.Authorization.Policies;
using Microsoft.AspNetCore.Authorization;


namespace AspNetCoreTemplate.Authorization.Attributes
{
    [AttributeUsage(
        AttributeTargets.Class |
        AttributeTargets.Method,
        AllowMultiple = false,
        Inherited = true)]
    public sealed class AuthorizePermissionAttribute
        : AuthorizeAttribute
    {
        public IReadOnlyList<string> Permissions { get; }

        public AuthorizePermissionAttribute(
            params string[] permissions)
        {
            Permissions = permissions
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.Ordinal)
                .ToArray();

            if (Permissions.Count == 0)
            {
                return;
            }

            Policy =
                PermissionAuthorizationPolicyProvider
                    .BuildPolicyName(Permissions);
        }
    }
}
