namespace oocak_aspnet.Models;

public class Token
{
    public int Id { get; set; }
    public string TokenId { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string Type { get; set; } = "session";
}