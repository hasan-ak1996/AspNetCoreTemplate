using AspNetCoreTemplate.Application.Contract.Authorization;
using AspNetCoreTemplate.Application.Contract.Common.Authorization;
using AspNetCoreTemplate.Authorization.Abstractions;


namespace AspNetCoreTemplate.Authorization.Permissions
{
    public sealed class PermissionChecker(
        ICurrentUser currentUser,
        IPermissionCache permissionCache)
        : IPermissionChecker
    {
        public async Task<bool> IsGrantedAsync(
            string permissionName,
            CancellationToken cancellationToken = default)
        {
            ValidatePermissionName(permissionName);

            if (!currentUser.IsAuthenticated ||
                string.IsNullOrWhiteSpace(currentUser.Id))
            {
                return false;
            }

            var permissions =
                await permissionCache.GetAsync(
                    currentUser.Id,
                    cancellationToken);

            return permissions.Contains(
                permissionName);
        }

        public async Task<bool> IsAnyGrantedAsync(
            IReadOnlyCollection<string> permissionNames,
            CancellationToken cancellationToken = default)
        {
            if (permissionNames.Count == 0)
            {
                return false;
            }

            foreach (var permissionName in permissionNames)
            {
                ValidatePermissionName(permissionName);
            }

            if (!currentUser.IsAuthenticated ||
                string.IsNullOrWhiteSpace(currentUser.Id))
            {
                return false;
            }

            var permissions =
                await permissionCache.GetAsync(
                    currentUser.Id,
                    cancellationToken);

            return permissionNames.Any(
                permissions.Contains);
        }

        private static void ValidatePermissionName(
            string permissionName)
        {
            if (string.IsNullOrWhiteSpace(permissionName))
            {
                throw new ArgumentException(
                    "Permission name cannot be empty.",
                    nameof(permissionName));
            }
        }
    }
}
