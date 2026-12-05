using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Domain.Common;
using AspNetCoreTemplate.Domain.Common.Auditing;
using AspNetCoreTemplate.Domain.Repositories;
using AspNetCoreTemplate.EntityFrameworkCore.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AspNetCoreTemplate.EntityFrameWorkCore.Repositories;

public class RepositoryBase<TEntity, TKey>(
    AspNetCoreTemplateDbContext dbContext)
    : IRepositoryBase<TEntity, TKey>,
      IScopedDependency
    where TEntity : Entity<TKey>
{
    protected readonly AspNetCoreTemplateDbContext DbContext = dbContext;

    protected DbSet<TEntity> Table =>
        DbContext.Set<TEntity>();

    public TEntity? Get(TKey id)
    {
        return Table.Find(id);
    }

    public async Task<TEntity?> GetAsync(
        TKey id,
        CancellationToken cancellationToken = default)
    {
        return await Table.FindAsync(
            [id],
            cancellationToken);
    }

    public IQueryable<TEntity> GetAll()
    {
        return Table;
    }

    public IQueryable<TEntity> GetAllIncluding(
        params Expression<Func<TEntity, object>>[] propertySelectors)
    {
        var query = Table.AsQueryable();

        foreach (var propertySelector in propertySelectors)
        {
            query = query.Include(propertySelector);
        }

        return query;
    }

    public List<TEntity> GetAllList()
    {
        return GetAll().ToList();
    }

    public async Task<List<TEntity>> GetAllListAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetAll()
            .ToListAsync(cancellationToken);
    }

    public TEntity? FirstOrDefault(
        Expression<Func<TEntity, bool>> predicate)
    {
        return GetAll()
            .FirstOrDefault(predicate);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await GetAll()
            .FirstOrDefaultAsync(
                predicate,
                cancellationToken);
    }

    public bool Any(
        Expression<Func<TEntity, bool>> predicate)
    {
        return GetAll()
            .Any(predicate);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await GetAll()
            .AnyAsync(
                predicate,
                cancellationToken);
    }

    public TEntity Insert(TEntity entity)
    {
        return Table.Add(entity).Entity;
    }

    public async Task<TEntity> InsertAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        var entry = await Table.AddAsync(
            entity,
            cancellationToken);

        return entry.Entity;
    }

    public TEntity Update(TEntity entity)
    {
        return Table.Update(entity).Entity;
    }

    public void SoftDelete(TEntity entity)
    {
        if (entity is not ISoftDelete)
        {
            HardDelete(entity);
            return;
        }

        var entry = DbContext.Entry(entity);

        entry.Property(nameof(ISoftDelete.IsDeleted))
            .CurrentValue = true;

        entry.State = EntityState.Modified;
    }

    public void SoftDelete(TKey id)
    {
        var entity = Get(id);

        if (entity is null)
        {
            return;
        }

        SoftDelete(entity);
    }

    public void SoftDelete(
        Expression<Func<TEntity, bool>> predicate)
    {
        var entities = GetAll()
            .Where(predicate)
            .ToList();

        foreach (var entity in entities)
        {
            SoftDelete(entity);
        }
    }

    public void HardDelete(TEntity entity)
    {
        Table.Remove(entity);
    }

    public void HardDelete(TKey id)
    {
        var entity = Get(id);

        if (entity is null)
        {
            return;
        }

        HardDelete(entity);
    }

    public void HardDelete(
        Expression<Func<TEntity, bool>> predicate)
    {
        var entities = GetAll()
            .Where(predicate)
            .ToList();

        if (entities.Count == 0)
        {
            return;
        }

        Table.RemoveRange(entities);
    }
}