using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Policies
{
    public sealed class PermissionAuthorizationPolicyProvider
        : DefaultAuthorizationPolicyProvider
    {
        private const string PolicyPrefix =
            "AspNetCoreTemplate.Permission:";

        public PermissionAuthorizationPolicyProvider(
            IOptions<AuthorizationOptions> options)
            : base(options)
        {
        }

        public override Task<AuthorizationPolicy?>
            GetPolicyAsync(string policyName)
        {
            if (!policyName.StartsWith(
                    PolicyPrefix,
                    StringComparison.Ordinal))
            {
                return base.GetPolicyAsync(policyName);
            }

            var encodedPermissions =
                policyName[PolicyPrefix.Length..];

            var permissions =
                DecodePermissions(encodedPermissions);

            var policy =
                new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .AddRequirements(
                        new PermissionAuthorizationRequirement(
                            permissions))
                    .Build();

            return Task.FromResult<AuthorizationPolicy?>(
                policy);
        }

        public static string BuildPolicyName(
            IReadOnlyCollection<string> permissions)
        {
            var value =
                string.Join(
                    "|",
                    permissions);

            var bytes =
                Encoding.UTF8.GetBytes(value);

            var encoded =
                Convert.ToBase64String(bytes);

            return $"{PolicyPrefix}{encoded}";
        }

        private static IReadOnlyList<string>
            DecodePermissions(
                string encodedPermissions)
        {
            var bytes =
                Convert.FromBase64String(
                    encodedPermissions);

            var value =
                Encoding.UTF8.GetString(bytes);

            return value
                .Split(
                    '|',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }
    }
}
