using AspNetCoreTemplate.Application.Contract.Common.Application;
using AspNetCoreTemplate.Application.Contract.Common.Dtos;
using AspNetCoreTemplate.Application.Contract.Uow;
using AspNetCoreTemplate.Domain.Common;
using AspNetCoreTemplate.Domain.Repositories;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Common
{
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
    {
        protected IRepositoryBase<TEntity, TKey> Repository { get; }

        protected IUnitOfWork UnitOfWork { get; }

        protected IMapper ObjectMapper { get; }

        protected AsyncCrudAppService(
            IRepositoryBase<TEntity, TKey> repository,
            IUnitOfWork unitOfWork,
            IMapper objectMapper)
        {
            Repository = repository;
            UnitOfWork = unitOfWork;
            ObjectMapper = objectMapper;
        }

        public virtual async Task<TGetEntityDto?> GetAsync(
            TKey id,
            CancellationToken cancellationToken = default)
        {
            var entity = await Repository.GetAsync(
                id,
                cancellationToken);

            if (entity is null)
            {
                return default;
            }

            return ObjectMapper.Map<TGetEntityDto>(entity);
        }

        public virtual async Task<PagedResultDto<TEntityDto>> GetAllAsync(
            TGetAllInput input,
            CancellationToken cancellationToken = default)
        {
            var query = CreateFilteredQuery(input);

            var totalCount = await CountAsync(
                query,
                cancellationToken);

            query = ApplySorting(
                query,
                input);

            query = ApplyPaging(
                query,
                input);

            var entities = await ToListAsync(
                query,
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
            if (input is not PagedResultRequestDto paging)
            {
                return query;
            }

            return query
                .Skip(paging.SkipCount)
                .Take(paging.MaxResultCount);
        }

        protected virtual async Task<int> CountAsync(
            IQueryable<TEntity> query,
            CancellationToken cancellationToken)
        {
            return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                .CountAsync(
                    query,
                    cancellationToken);
        }

        protected virtual async Task<List<TEntity>> ToListAsync(
            IQueryable<TEntity> query,
            CancellationToken cancellationToken)
        {
            return await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
                .ToListAsync(
                    query,
                    cancellationToken);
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
}
