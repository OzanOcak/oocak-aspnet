namespace oocak_aspnet.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; } // Nullable, just like your Drizzle schema
    public string Role { get; set; } = "user";
}