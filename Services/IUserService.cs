using oocak_aspnet.Models;
using oocak_aspnet.DTOs;


namespace oocak_aspnet.Services;

public interface IUserService
{
    Task<UserProfileDto?> GetUserProfileAsync(int userId);
    Task<User> CreateUserAsync(string username, string email, string? password);
    Task<bool> UpdateUserNameAsync(int userId, string newName);
    Task<bool> DeleteUserAsync(int userId);
}