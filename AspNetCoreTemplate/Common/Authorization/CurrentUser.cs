using AspNetCoreTemplate.Application.Contract.Common.Authorization;
using AspNetCoreTemplate.Application.Contract.Common.DependencyInjection;
using System.Security.Claims;

namespace AspNetCoreTemplate.Host.Common.Authorization
{
    public sealed class CurrentUser(
       IHttpContextAccessor httpContextAccessor)
       : ICurrentUser, IScopedDependency
    {
        private ClaimsPrincipal User =>
            httpContextAccessor.HttpContext?.User
            ?? new ClaimsPrincipal();

        public string? Id =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? UserName =>
            User.Identity?.Name;

        public string? Email =>
            User.FindFirstValue(ClaimTypes.Email);

        public bool IsAuthenticated =>
            User.Identity?.IsAuthenticated == true;

        public bool IsInRole(string role)
        {
            return User.IsInRole(role);
        }
    }
}
