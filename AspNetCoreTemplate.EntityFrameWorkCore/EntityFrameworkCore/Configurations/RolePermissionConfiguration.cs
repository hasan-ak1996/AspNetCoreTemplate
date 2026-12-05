using AspNetCoreTemplate.Domain.Authorization.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Configurations
{
    public class RolePermissionConfiguration
        : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("RolePermissions");

            builder.Property(x => x.RoleId)
                .HasMaxLength(450)
                .IsRequired();

            builder.HasIndex(x => new { x.RoleId, x.PermissionId })
                .IsUnique();

            builder.HasQueryFilter(x =>
            !x.Role.IsDeleted);

            builder.HasOne(x => x.Role)
                .WithMany()
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Permission)
                .WithMany()
                .HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
