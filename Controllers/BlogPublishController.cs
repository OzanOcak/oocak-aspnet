using Microsoft.AspNetCore.Mvc;
using oocak_aspnet.Services;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/admin/blogpost")]
public class BlogPublishController : ControllerBase
{
    private readonly IBlogService _blogService;


    public BlogPublishController(IBlogService blogService)
    {
        _blogService = blogService;
    }

    // POST: /api/admin/blogpost/{slug}/publish
    [HttpPost("{slug}/publish")]
    public async Task<IActionResult> PublishPost(string slug)
    {
        
        await _blogService.PublishPostAsync(slug);
        return Ok(new { message = $"Post {slug} published successfully" });
    }

    // POST: /api/admin/blogpost/{slug}/unpublish
    [HttpPost("{slug}/unpublish")]
    public async Task<IActionResult> UnpublishPost(string slug)
    {
        await _blogService.UnpublishPostAsync(slug);
        return Ok(new { message = $"Post {slug} unpublished successfully" });
    }
}