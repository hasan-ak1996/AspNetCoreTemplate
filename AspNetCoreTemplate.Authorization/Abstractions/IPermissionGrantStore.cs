using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Abstractions
{
    public interface IPermissionGrantStore
    {
        Task<HashSet<string>> GetGrantedPermissionsAsync(
            string userId,
            CancellationToken cancellationToken = default);
    }
}
