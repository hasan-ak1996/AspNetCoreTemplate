using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Dtos
{
    /// <summary>
    /// Request for paging and sorting.
    /// </summary>
    public class PagedAndSortedResultRequestDto
        : PagedResultRequestDto
    {
        public string? Sorting { get; set; }
    }
}
