namespace Nyomtatvanyok.Logic.Interfaces
{
    public interface ICurrentUserService
    {
        Task<string> GetUserIdAsync();

        Task RequireRoleAsync(string role);

        Task<bool> IsInRoleAsync(string role);
    }
}