using AspNetCoreTemplate.Domain.Authorization.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");

            builder.Property(x => x.Name)
                .HasMaxLength(128)
                .IsRequired();

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.Property(x => x.DisplayName)
                .HasMaxLength(256);

            builder.Property(x => x.Description)
                .HasMaxLength(1024);
        }
    }
}
