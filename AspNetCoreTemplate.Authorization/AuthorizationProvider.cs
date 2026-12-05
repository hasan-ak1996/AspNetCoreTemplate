using AspNetCoreTemplate.Authorization.Permissions;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization
{
    public abstract class AuthorizationProvider
    {
        public abstract void SetPermissions(
            IPermissionDefinitionContext context);
    }
}
