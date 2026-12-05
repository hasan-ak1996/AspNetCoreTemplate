using AspNetCoreTemplate.Domain.Authorization.Permissions;
using AspNetCoreTemplate.Domain.Authorization.Roles;
using AspNetCoreTemplate.Domain.Authorization.Users;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Extensions;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore
{
    public class AspNetCoreTemplateDbContext(DbContextOptions<AspNetCoreTemplateDbContext> options) :
        IdentityDbContext<User, Role, string>(options)
    {
        public DbSet<Permission> Permissions => Set<Permission>();

        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AspNetCoreTemplateDbContext).Assembly);

            modelBuilder.ApplySoftDeleteQueryFilters();
        }
    }
}
