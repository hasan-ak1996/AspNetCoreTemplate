using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    public interface IPermissionCache
    {
        Task<HashSet<string>> GetAsync(
            string userId,
            CancellationToken cancellationToken = default);

        Task RemoveAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}
