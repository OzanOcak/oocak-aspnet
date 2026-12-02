using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api")]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommentsController(AppDbContext db)
    {
        _db = db;
    }

    // POST: /api/posts/{postId}/comments
    [HttpPost("posts/{postId}/comments")]
    public async Task<IActionResult> CreateComment(string postId, [FromBody] CreateCommentDto dto)
    {
        var comment = new Comment
        {
            Content = dto.Content,
            UserId = dto.UserId ?? "guest-user",
            BlogId = postId,
            LikeCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { comment });
    }

    // GET: /api/posts/{postId}/comments
    [HttpGet("posts/{postId}/comments")]
    public async Task<IActionResult> GetCommentsByBlogId(string postId)
    {
        var commentsList = await _db.Comments
            .Where(c => c.BlogId == postId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return Ok(new { comments = commentsList });
    }

    // POST: /api/comments/{commentId}/likecomment
    [HttpPost("comments/{commentId}/likecomment")]
    public async Task<IActionResult> LikeComment(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        comment.LikeCount++;
        await _db.SaveChangesAsync();

        return Ok(new { comment });
    }

    // POST: /api/comments/{commentId}/unlikecomment
    [HttpPost("comments/{commentId}/unlikecomment")]
    public async Task<IActionResult> UnlikeComment(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        if (comment.LikeCount > 0)
        {
            comment.LikeCount--;
            await _db.SaveChangesAsync();
        }

        return Ok(new { comment });
    }

    // DELETE: /api/comments/{commentId}
    [HttpDelete("comments/{commentId}")]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Comment deleted successfully" });
    }

    // PATCH: /api/comments/{commentId}
    [HttpPatch("comments/{commentId}")]
    public async Task<IActionResult> EditComment(int commentId, [FromBody] EditCommentDto dto)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        comment.Content = dto.Content;
        await _db.SaveChangesAsync();

        return Ok(new { message = "Comment updated successfully" });
    }
}

// DTOs (Data Transfer Objects) to receive data from the frontend
public class CreateCommentDto
{
    public string Content { get; set; } = string.Empty;
    public string? UserId { get; set; }
}

public class EditCommentDto
{
    public string Content { get; set; } = string.Empty;
}