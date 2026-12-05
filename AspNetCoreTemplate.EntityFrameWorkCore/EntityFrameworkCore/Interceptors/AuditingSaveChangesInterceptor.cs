using AspNetCoreTemplate.Application.Contract.Common.Authorization;
using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Common.Timing;
using AspNetCoreTemplate.Domain.Common;
using AspNetCoreTemplate.Domain.Common.Auditing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AspNetCoreTemplate.EntityFrameWorkCore.EntityFrameworkCore.Interceptors;

public sealed class AuditingSaveChangesInterceptor(
    ICurrentUser currentUser,
    IClock clock
    )
    : SaveChangesInterceptor
    //,
    //  IScopedDependency
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAuditing(eventData.Context);

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditing(eventData.Context);

        return base.SavingChangesAsync(
            eventData,
            result,
            cancellationToken);
    }

    private void ApplyAuditing(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    ApplyCreationAudit(entry);
                    break;

                case EntityState.Modified:
                    ApplyModificationAudit(entry);
                    break;

                case EntityState.Deleted:
                    // Physical delete.
                    // There is no deletion audit to persist because
                    // the database row itself will be removed.
                    if (entry.Entity is ISoftDelete softDelete)
                    {
                        // Convert physical delete to soft delete.
                        //softDelete.IsDeleted = true;
                        entry.State = EntityState.Modified;

                        // Apply modification and deletion audit fields.
                        ApplyModificationAudit(entry);
                    }
                    break;

                //case EntityState.Deleted:
                //    ApplyDeletionAudit(entry);
                //    break;
            }
        }
    }

    private void ApplyCreationAudit(EntityEntry entry)
    {
        if (entry.Entity is IHasCreationTime creationEntity)
        {
            creationEntity.CreationTime = clock.UtcNow;
        }

        if (entry.Entity is IHasCreator<string> creatorEntity)
        {
            creatorEntity.CreatorId = GetCurrentUserId();
        }
    }

    private void ApplyModificationAudit(EntityEntry entry)
    {
        if (entry.Entity is IHasModificationTime modificationEntity)
        {
            modificationEntity.LastModificationTime = clock.UtcNow;
        }

        if (entry.Entity is IHasModifier<string> modifierEntity)
        {
            modifierEntity.LastModifierId = GetCurrentUserId();
        }
        // SoftDelete is implemented by RepositoryBase by changing
        // IsDeleted to true. Therefore, it reaches the interceptor
        // as EntityState.Modified.
        //
        // We detect that change here and apply deletion auditing.

        if (IsSoftDelete(entry))
        {
            ApplyDeletionAudit(entry);
        }
    }

    private bool IsSoftDelete(EntityEntry entry)
    {
        if (entry.Entity is not ISoftDelete)
        {
            return false;
        }

        var property = entry.Property(nameof(ISoftDelete.IsDeleted));

        var originalValue = property.OriginalValue;
        var currentValue = property.CurrentValue;

        return originalValue is false
               && currentValue is true;
    }

    private void ApplyDeletionAudit(EntityEntry entry)
    {
        if (entry.Entity is IHasDeletionTime deletionEntity)
        {
            deletionEntity.DeletionTime = clock.UtcNow;
        }

        if (entry.Entity is IHasDeleter<string> deleterEntity)
        {
            deleterEntity.DeleterId = GetCurrentUserId();
        }
    }

    private string? GetCurrentUserId()
    {
        return currentUser.IsAuthenticated
            ? currentUser.Id
            : null;
    }
}