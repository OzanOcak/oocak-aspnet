using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.DTOs;
using oocak_aspnet.Services;
using Microsoft.AspNetCore.Authorization;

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
    [Authorize(Policy = "create_comment")] // <-- Requires any logged-in user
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
    [Authorize(Policy = "delete_comment")]
    public async Task<IActionResult> DeleteComment(int commentId)
    {
        // 1. Get the logged-in user's ID and Role from the JWT token
        var userIdClaim = User.FindFirst("id")?.Value;
        var userRole = User.FindFirst("role")?.Value;

        if (!int.TryParse(userIdClaim, out int userId))
            return Unauthorized(new { message = "Invalid token." });

        // 2. Fetch the comment from the database
        var comment = await _commentService.GetCommentByIdAsync(commentId);
        if (comment == null) 
            return NotFound(new { message = "Comment not found" });

        // 3. Check ownership: If they are NOT an admin AND NOT the owner, block them.
        // (Note: Your Comment model has UserId as a string right now, so we compare string to string)
        if (userRole != "admin" && comment.UserId != userId.ToString())
            return Forbid(); // Returns 403 Forbidden

        // 4. Delete the comment (Fixed the '!' bug here)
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

