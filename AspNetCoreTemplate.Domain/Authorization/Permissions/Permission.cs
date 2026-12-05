using AspNetCoreTemplate.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Domain.Authorization.Permissions
{
    public class Permission : Entity<long>
    {
        public string Name { get; set; } = string.Empty;

        public string? DisplayName { get; set; }

        public string? Description { get; set; }
    }
}
