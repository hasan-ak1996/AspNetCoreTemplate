using AspNetCoreTemplate.Domain.Common.Auditing;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Domain.Authorization.Roles
{
    public class AppRole : IdentityRole<string>,
        IHasCreationTime,
        IHasCreator<string>,
        IHasModificationTime,
        IHasModifier<string>,
        ISoftDelete,
        IHasDeletionTime,
        IHasDeleter<string>
    {
        public DateTime CreationTime { get; set; }
        public string? CreatorId { get; set; }

        public DateTime? LastModificationTime { get; set; }
        public string? LastModifierId { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletionTime { get; set; }
        public string? DeleterId { get; set; }
    }
}
