using AspNetCoreTemplate.Domain.Authorization.Roles;
using AspNetCoreTemplate.Domain.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace AspNetCoreTemplate.Domain.Authorization.Permissions
{
    public class RolePermission : Entity<long>
    {
        public string RoleId { get; set; } = string.Empty;

        public long PermissionId { get; set; }

        public Role Role { get; set; } = default!;

        public Permission Permission { get; set; } = default!;
    }
}
