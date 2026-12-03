namespace oocak_aspnet.Models;

public class OAuthIdentity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Provider { get; set; } = string.Empty; // "google"
    public string ProviderUserId { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
}