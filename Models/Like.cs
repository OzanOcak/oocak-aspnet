namespace oocak_aspnet.Models;

public class Like
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public int LikesCount { get; set; }
}