using AspNetCoreTemplate.Application.Contract.Authorization;
using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Authorization;
using AspNetCoreTemplate.Authorization.Permissions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Authorization
{
    public sealed class AppAuthorizationProvider : AuthorizationProvider, ISingletonDependency
    {
        public override void SetPermissions(IPermissionDefinitionContext context)
        {
            // Application permissions will be defined here later. } }
            var users = context.CreatePermission(
            PermissionNames.Users.Default,
            "Users");

            users.CreateChildPermission(
                PermissionNames.Users.View,
                "View users");

            users.CreateChildPermission(
                PermissionNames.Users.Create,
                "Create users");

            users.CreateChildPermission(
                PermissionNames.Users.Update,
                "Update users");

            users.CreateChildPermission(
                PermissionNames.Users.Delete,
                "Delete users");

            var roles = context.CreatePermission(
                PermissionNames.Roles.Default,
                "Roles");

            roles.CreateChildPermission(
                PermissionNames.Roles.View,
                "View roles");

            roles.CreateChildPermission(
                PermissionNames.Roles.Create,
                "Create roles");

            roles.CreateChildPermission(
                PermissionNames.Roles.Update,
                "Update roles");

            roles.CreateChildPermission(
                PermissionNames.Roles.Delete,
                "Delete roles");
        }
    }
}
