using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Application.Contract.Common.Timing;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Common.Timing
{
    public sealed class Clock : IClock
    {
        public DateTime UtcNow =>
            DateTime.UtcNow;
    }
}
