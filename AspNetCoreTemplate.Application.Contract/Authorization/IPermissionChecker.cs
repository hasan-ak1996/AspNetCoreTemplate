using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Authorization
{
    public interface IPermissionChecker
    {
        Task<bool> IsGrantedAsync(
            string permissionName,
            CancellationToken cancellationToken = default);

        Task<bool> IsAnyGrantedAsync(
            IReadOnlyCollection<string> permissionNames,
            CancellationToken cancellationToken = default);
    }
}
