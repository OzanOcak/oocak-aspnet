using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    // POST: /api/posts/{postId}/comments
    [HttpPost("posts/{postId}/comments")]
    public async Task<IActionResult> CreateComment(string postId, [FromBody] CreateCommentDto dto)
    {
        var comment = await _commentService.CreateCommentAsync(postId, dto.Content, dto.UserId);
        return StatusCode(201, new { comment });
    }

    // GET: /api/posts/{postId}/comments
    [HttpGet("posts/{postId}/comments")]
    public async Task<IActionResult> GetCommentsByBlogId(string postId)
    {
        var commentsList = await _commentService.GetCommentsByBlogIdAsync(postId);
        return Ok(new { comments = commentsList });
    }

    
    // GET: /api/blogpost/{postId}/commentcount  
    [HttpGet("blogpost/{postId}/commentcount")]
    public async Task<IActionResult> GetCommentCount(string postId)
    {
        var commentsList = await _commentService.GetCommentsByBlogIdAsync(postId);
        return Ok(new { count = commentsList.Count });
    }
    
    // POST: /api/comments/{commentId}/likecomment
    [HttpPost("comments/{commentId}/likecomment")]
    public async Task<IActionResult> LikeComment(int commentId)
    {
        var comment = await _commentService.LikeCommentAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        return Ok(new { comment });
    }

    // POST: /api/comments/{commentId}/unlikecomment
    [HttpPost("comments/{commentId}/unlikecomment")]
    public async Task<IActionResult> UnlikeComment(int commentId)
    {
        var comment = await _commentService.UnlikeCommentAsync(commentId);
        if (comment == null) return NotFound(new { message = "Comment not found" });

        return Ok(new { comment });
    }

    // DELETE: /api/comments/{commentId}
    [HttpDelete("comments/{commentId}")]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        var success = await _commentService.DeleteCommentAsync(commentId);
        if (success) return NotFound(new { message = "Comment not found" });

        return Ok(new { message = "Comment deleted successfully" });
    }

    // PATCH: /api/comments/{commentId}
    [HttpPatch("comments/{commentId}")]
    public async Task<IActionResult> EditComment(int commentId, [FromBody] EditCommentDto dto)
    {
        var success = await _commentService.EditCommentAsync(commentId, dto.Content);
        if (!success) return NotFound(new { message = "Comment not found" });

        return Ok(new { message = "Comment updated successfully" });
    }
}

