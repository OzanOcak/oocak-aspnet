using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public interface IAdminService
{
    Task<(List<User> Users, int TotalCount)> GetAllUsersAsync(string? search, int page, int limit);
    Task<int> CountUsersAsync();
    Task<(bool Success, string? Error)> UpdateUserRoleAsync(int userId, string newRole);
    Task<bool> DeleteUserAsync(int userId);
}