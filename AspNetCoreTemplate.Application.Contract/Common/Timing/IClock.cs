using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Timing
{
    public interface IClock : ISingletonDependency
    {
        DateTime UtcNow { get; }
    }
}
