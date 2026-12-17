using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using Nyomtatvanyok.Logic.Interfaces;

namespace Nyomtatvanyok.Web.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly AuthenticationStateProvider _provider;

        public CurrentUserService(
            AuthenticationStateProvider provider)
        {
            _provider = provider;
        }

        public async Task<string> GetUserIdAsync()
        {
            var state =
                await _provider.GetAuthenticationStateAsync();

            var user = state.User;

            var userId = user.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (user.Identity?.IsAuthenticated != true ||
                string.IsNullOrEmpty(userId))
            {
                throw new UnauthorizedAccessException(
                    "Bejelentkezés szükséges.");
            }

            return userId;
        }

        public async Task RequireRoleAsync(string role)
        {
            var state =
                await _provider.GetAuthenticationStateAsync();

            if (state.User.Identity?.IsAuthenticated != true ||
                !state.User.IsInRole(role))
            {
                throw new UnauthorizedAccessException(
                    "Nincs megfelelő jogosultság.");
            }
        }

        public async Task<bool> IsInRoleAsync(string role)
        {
            var state =
                await _provider.GetAuthenticationStateAsync();

            return state.User.Identity?.IsAuthenticated == true &&
                   state.User.IsInRole(role);
        }
    }
}