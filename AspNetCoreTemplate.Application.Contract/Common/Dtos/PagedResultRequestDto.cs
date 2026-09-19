using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Dtos
{
    /// <summary>
    /// Base request for paging.
    /// </summary>
    public class PagedResultRequestDto
    {
        public int SkipCount { get; set; }

        public int MaxResultCount { get; set; } = 10;
    }
}
