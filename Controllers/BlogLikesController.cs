using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/blogpost/{postId}")]
public class BlogLikesController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogLikesController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    [HttpGet("bloglikes")]
    public async Task<IActionResult> GetLikes(string postId)
    {
        // Look for the row with this slug
        var likes = await _blogService.GetLikesCountAsync(postId);
        return Ok(new { postId, likes });
    }

    [HttpPost("likeblog")]
    public async Task<IActionResult> LikeBlog(string postId)
    {
        var likes = await _blogService.LikeBlogAsync(postId);
        return Ok(new { postId, likes, message = "Liked!" });
    }

    [HttpPost("unlikeblog")]
    public async Task<IActionResult> UnlikeBlog(string postId)
    {
        var likes = await _blogService.UnlikeBlogAsync(postId);
        return Ok(new { postId, likes, message = "Unliked!" });
    }
}