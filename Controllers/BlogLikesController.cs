using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Controllers;

[ApiController]
[Route("api/blogpost/{postId}")]
public class BlogLikesController : ControllerBase
{
    private readonly AppDbContext _db;

    public BlogLikesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("bloglikes")]
    public async Task<IActionResult> GetLikes(string postId)
    {
        // Look for the row with this slug
        var likeRecord = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == postId);
        var likes = likeRecord?.LikesCount ?? 0;
        
        return Ok(new { postId, likes });
    }

    [HttpPost("likeblog")]
    public async Task<IActionResult> LikeBlog(string postId)
    {
        var likeRecord = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == postId);

        if (likeRecord == null)
        {
            likeRecord = new Like { Slug = postId, LikesCount = 1 };
            _db.Likes.Add(likeRecord);
        }
        else
        {
            likeRecord.LikesCount++;
        }

        await _db.SaveChangesAsync();
        return Ok(new { postId, likes = likeRecord.LikesCount, message = "Liked!" });
    }

    [HttpPost("unlikeblog")]
    public async Task<IActionResult> UnlikeBlog(string postId)
    {
        var likeRecord = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == postId);

        if (likeRecord != null && likeRecord.LikesCount > 0)
        {
            likeRecord.LikesCount--;
            await _db.SaveChangesAsync();
        }

        return Ok(new { postId, likes = likeRecord?.LikesCount ?? 0, message = "Unliked!" });
    }
}