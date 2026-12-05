using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using AspNetCoreTemplate.Authorization.Abstractions;
using Microsoft.Extensions.Caching.Hybrid;
using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Authorization.Permissions
{
    public sealed class PermissionCache(
        HybridCache cache,
        IPermissionGrantStore permissionGrantStore)
        : IPermissionCache, IScopedDependency
    {
        private const string CacheKeyPrefix = "permissions:user:";

        private static readonly HybridCacheEntryOptions CacheOptions =
            new()
            {
                Expiration = TimeSpan.FromMinutes(5),
                LocalCacheExpiration = TimeSpan.FromMinutes(1)
            };

        public async Task<HashSet<string>> GetAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            var cacheKey = BuildCacheKey(userId);

            return await cache.GetOrCreateAsync(
                cacheKey,
                async cancel =>
                    await permissionGrantStore
                        .GetGrantedPermissionsAsync(
                            userId,
                            cancel),
                CacheOptions,
                cancellationToken: cancellationToken);
        }

        public async Task RemoveAsync(
            string userId,
            CancellationToken cancellationToken = default)
        {
            await cache.RemoveAsync(
                BuildCacheKey(userId),
                cancellationToken);
        }

        private static string BuildCacheKey(
            string userId)
        {
            return $"{CacheKeyPrefix}{userId}";
        }
    }
}
