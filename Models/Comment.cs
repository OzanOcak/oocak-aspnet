namespace oocak_aspnet.Models;

public class Comment
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    
    // Temporarily a string. When we add auth later, we will change this to an int foreign key.
    public string UserId { get; set; } = string.Empty; 
    
    public string BlogId { get; set; } = string.Empty;
    public int LikeCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}