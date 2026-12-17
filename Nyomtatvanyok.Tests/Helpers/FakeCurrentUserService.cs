using Nyomtatvanyok.Logic.Interfaces;

namespace Nyomtatvanyok.Tests.Helpers
{
    public class FakeCurrentUserService : ICurrentUserService
    {
        private readonly string _role;

        public FakeCurrentUserService(string role = "Admin")
        {
            _role = role;
        }

        public Task<string> GetUserIdAsync()
        {
            return Task.FromResult("test-user");
        }

        public Task<bool> IsInRoleAsync(string role)
        {
            return Task.FromResult(_role == role);
        }

        public Task RequireRoleAsync(string role)
        {
            if (_role != role)
            {
                throw new UnauthorizedAccessException();
            }

            return Task.CompletedTask;
        }
    }
}