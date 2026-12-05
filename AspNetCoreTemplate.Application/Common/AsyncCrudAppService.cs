using AspNetCoreTemplate.Application.Contract.Common.Application;
using AspNetCoreTemplate.Application.Contract.Common.Dtos;
using AspNetCoreTemplate.Domain.Common;
using AspNetCoreTemplate.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreTemplate.Application.Common;

public abstract class AsyncCrudAppService<
    TEntity,
    TGetEntityDto,
    TEntityDto,
    TKey,
    TGetAllInput,
    TCreateInput,
    TUpdateInput>
    : ApplicationService,
      IAsyncCrudAppService<
          TGetEntityDto,
          TEntityDto,
          TKey,
          TGetAllInput,
          TCreateInput,
          TUpdateInput>
    where TEntity : Entity<TKey>
    where TGetAllInput : PagedAndSortedResultRequestDto
{
    protected IRepositoryBase<TEntity, TKey> Repository { get; }

    protected AsyncCrudAppService(
        IRepositoryBase<TEntity, TKey> repository)
    {
        Repository = repository;
    }

    public virtual async Task<TGetEntityDto?> GetAsync(
        TKey id,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetEntityByIdAsync(
            id,
            cancellationToken);

        if (entity is null)
        {
            return default;
        }

        return MapToGetEntityDto(entity);
    }

    public virtual async Task<PagedResultDto<TEntityDto>> GetAllAsync(
        TGetAllInput input,
        CancellationToken cancellationToken = default)
    {
        var query = CreateFilteredQuery(input);

        var totalCount = await query.CountAsync(
            cancellationToken);

        query = ApplySorting(
            query,
            input);

        query = ApplyPaging(
            query,
            input);

        var entities = await query.ToListAsync(
            cancellationToken);

        var items = ObjectMapper.Map<List<TEntityDto>>(
            entities);

        return new PagedResultDto<TEntityDto>
        {
            TotalCount = totalCount,
            Items = items
        };
    }

    public virtual async Task<TGetEntityDto> CreateAsync(
        TCreateInput input,
        CancellationToken cancellationToken = default)
    {
        var entity = MapToEntity(input);

        Repository.Insert(entity);

        await UnitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToGetEntityDto(entity);
    }

    public virtual async Task<TGetEntityDto?> UpdateAsync(
        TUpdateInput input,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetEntityForUpdateAsync(
            input,
            cancellationToken);

        if (entity is null)
        {
            return default;
        }

        MapToEntity(
            input,
            entity);

        Repository.Update(entity);

        await UnitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToGetEntityDto(entity);
    }

    public virtual async Task DeleteAsync(
        TKey id,
        CancellationToken cancellationToken = default)
    {
        var entity = await Repository.GetAsync(
            id,
            cancellationToken);

        if (entity is null)
        {
            return;
        }

        Repository.SoftDelete(entity);

        await UnitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    protected virtual TEntity MapToEntity(
        TCreateInput input)
    {
        return ObjectMapper.Map<TEntity>(
            input);
    }

    protected virtual void MapToEntity(
        TUpdateInput input,
        TEntity entity)
    {
        ObjectMapper.Map(
            input,
            entity);
    }

    protected virtual TGetEntityDto MapToGetEntityDto(
        TEntity entity)
    {
        return ObjectMapper.Map<TGetEntityDto>(
            entity);
    }

    protected virtual IQueryable<TEntity> CreateFilteredQuery(
        TGetAllInput input)
    {
        return Repository.GetAll();
    }

    protected virtual async Task<TEntity?> GetEntityByIdAsync(
        TKey id,
        CancellationToken cancellationToken)
    {
        return await Repository.GetAsync(
            id,
            cancellationToken);
    }

    protected virtual IQueryable<TEntity> ApplySorting(
        IQueryable<TEntity> query,
        TGetAllInput input)
    {
        return query;
    }

    protected virtual IQueryable<TEntity> ApplyPaging(
        IQueryable<TEntity> query,
        TGetAllInput input)
    {
        return query
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);
    }

    protected virtual async Task<TEntity?> GetEntityForUpdateAsync(
        TUpdateInput input,
        CancellationToken cancellationToken)
    {
        return await Repository.GetAsync(
            GetUpdateEntityId(input),
            cancellationToken);
    }

    protected abstract TKey GetUpdateEntityId(
        TUpdateInput input);
}