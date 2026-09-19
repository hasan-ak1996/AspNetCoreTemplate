using AspNetCoreTemplate.Application.Contract.Common.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Application
{
    /// <summary>
    /// Defines common asynchronous CRUD operations.
    /// </summary>
    public interface IAsyncCrudAppService<
        TGetEntityDto,
        TEntityDto,
        TKey,
        TGetAllInput,
        TCreateInput,
        TUpdateInput>
        : IApplicationService
    {
        Task<TGetEntityDto?> GetAsync(
            TKey id,
            CancellationToken cancellationToken = default);

        Task<PagedResultDto<TEntityDto>> GetAllAsync(
            TGetAllInput input,
            CancellationToken cancellationToken = default);

        Task<TGetEntityDto> CreateAsync(
            TCreateInput input,
            CancellationToken cancellationToken = default);

        Task<TGetEntityDto?> UpdateAsync(
            TUpdateInput input,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            TKey id,
            CancellationToken cancellationToken = default);
    }
}
