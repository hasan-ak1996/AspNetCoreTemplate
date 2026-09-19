using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Dtos
{
    /// <summary>
    /// Represents a paged result.
    /// </summary>
    public class PagedResultDto<T>
    {
        public int TotalCount { get; set; }

        public IReadOnlyList<T> Items { get; set; } = [];
    }
}
