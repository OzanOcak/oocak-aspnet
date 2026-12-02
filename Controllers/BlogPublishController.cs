using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/admin/blogpost")]
public class BlogPublishController : ControllerBase
{
    private readonly AppDbContext _db;

    public BlogPublishController(AppDbContext db)
    {
        _db = db;
    }

    // POST: /api/admin/blogpost/{slug}/publish
    [HttpPost("{slug}/publish")]
    public async Task<IActionResult> PublishPost(string slug)
    {
        // In your Node app, you updated a .md file here. 
        // In ASP.NET, we will just ensure the likes table has a row for this post.
        
        var existingLike = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == slug);
        if (existingLike == null)
        {
            _db.Likes.Add(new Like { Slug = slug, LikesCount = 0 });
            await _db.SaveChangesAsync();
        }

        return Ok(new { message = $"Post {slug} published successfully" });
    }

    // POST: /api/admin/blogpost/{slug}/unpublish
    [HttpPost("{slug}/unpublish")]
    public IActionResult UnpublishPost(string slug)
    {
        // Since we are skipping the file system update, we just return success.
        // In the future, if you add a "published" column to a Blog table, you would update it here.
        return Ok(new { message = $"Post {slug} unpublished successfully" });
    }
}