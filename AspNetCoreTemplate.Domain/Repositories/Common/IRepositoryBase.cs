using AspNetCoreTemplate.Domain.Common;
using System.Linq.Expressions;

namespace AspNetCoreTemplate.Domain.Repositories;

public interface IRepositoryBase<TEntity, TKey>
    where TEntity : Entity<TKey>
{
    TEntity? Get(TKey id);

    Task<TEntity?> GetAsync(
        TKey id,
        CancellationToken cancellationToken = default);

    IQueryable<TEntity> GetAll();

    IQueryable<TEntity> GetAllIncluding(
        params Expression<Func<TEntity, object>>[] propertySelectors);

    List<TEntity> GetAllList();

    Task<List<TEntity>> GetAllListAsync(
        CancellationToken cancellationToken = default);

    TEntity? FirstOrDefault(
        Expression<Func<TEntity, bool>> predicate);

    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    bool Any(
        Expression<Func<TEntity, bool>> predicate);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    TEntity Insert(TEntity entity);

    Task<TEntity> InsertAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    TEntity Update(TEntity entity);

    void SoftDelete(TEntity entity);

    void SoftDelete(TKey id);

    void SoftDelete(
        Expression<Func<TEntity, bool>> predicate);

    void HardDelete(TEntity entity);

    void HardDelete(TKey id);

    void HardDelete(
        Expression<Func<TEntity, bool>> predicate);
}