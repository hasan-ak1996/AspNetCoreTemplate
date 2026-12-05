using AspNetCoreTemplate.Application.Contract.Authorization;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Policies
{
    public sealed class PermissionAuthorizationHandler(
        IPermissionChecker permissionChecker)
        : AuthorizationHandler<
            PermissionAuthorizationRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionAuthorizationRequirement requirement)
        {
            if (requirement.Permissions.Count == 0)
            {
                return;
            }

            var isGranted =
                await permissionChecker.IsAnyGrantedAsync(
                    requirement.Permissions);

            if (isGranted)
            {
                context.Succeed(requirement);
            }
        }
    }
}
