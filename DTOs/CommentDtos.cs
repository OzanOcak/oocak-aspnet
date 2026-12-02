namespace oocak_aspnet.DTOs;

public class CreateCommentDto
{
    public string Content { get; set; } = string.Empty;
    public string? UserId { get; set; }
}

public class EditCommentDto
{
    public string Content { get; set; } = string.Empty;
}