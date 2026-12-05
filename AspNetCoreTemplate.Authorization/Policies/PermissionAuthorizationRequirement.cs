using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Policies
{
    public sealed class PermissionAuthorizationRequirement
        : IAuthorizationRequirement
    {
        public IReadOnlyList<string> Permissions { get; }

        public PermissionAuthorizationRequirement(
            IReadOnlyList<string> permissions)
        {
            Permissions = permissions;
        }
    }
}
