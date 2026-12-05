using AspNetCoreTemplate.Domain.Common.Auditing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore.Extensions
{
    public static class ModelBuilderExtensions
    {
        public static void ApplySoftDeleteQueryFilters(
            this ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model
                         .GetEntityTypes())
            {
                if (!typeof(ISoftDelete)
                    .IsAssignableFrom(entityType.ClrType))
                {
                    continue;
                }

                var method = typeof(ModelBuilderExtensions)
                    .GetMethod(
                        nameof(ApplySoftDeleteQueryFilter),
                        System.Reflection.BindingFlags.Static |
                        System.Reflection.BindingFlags.NonPublic)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(
                    null,
                    [modelBuilder]);
            }
        }

        private static void ApplySoftDeleteQueryFilter<TEntity>(
            ModelBuilder modelBuilder)
            where TEntity : class, ISoftDelete
        {
            modelBuilder.Entity<TEntity>()
                .HasQueryFilter(
                    x => !x.IsDeleted);
        }
    }
}
