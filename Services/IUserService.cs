using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public interface IUserService
{
    Task<User?> GetUserProfileAsync(int userId);
    Task<User> CreateUserAsync(string username, string email, string? password);
    Task<bool> UpdateUserNameAsync(int userId, string newName);
    Task<bool> DeleteUserAsync(int userId);
}