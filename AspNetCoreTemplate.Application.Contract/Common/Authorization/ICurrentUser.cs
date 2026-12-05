using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Common.Authorization
{
    public interface ICurrentUser : IScopedDependency
    {
        string? Id { get; }

        string? UserName { get; }

        string? Email { get; }

        bool IsAuthenticated { get; }

        bool IsInRole(string role);
    }
}
