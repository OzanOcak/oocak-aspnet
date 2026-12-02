using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public class BlogService : IBlogService
{
    private readonly AppDbContext _db;

    public BlogService(AppDbContext db)
    {
        _db = db;
    }

    // --- LIKES LOGIC ---

    public async Task<int> GetLikesCountAsync(string postId)
    {
        var likeRecord = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == postId);
        return likeRecord?.LikesCount ?? 0;
    }

    public async Task<int> LikeBlogAsync(string postId)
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
        return likeRecord.LikesCount;
    }

    public async Task<int> UnlikeBlogAsync(string postId)
    {
        var likeRecord = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == postId);

        if (likeRecord != null && likeRecord.LikesCount > 0)
        {
            likeRecord.LikesCount--;
            await _db.SaveChangesAsync();
        }

        return likeRecord?.LikesCount ?? 0;
    }

    // --- PUBLISHING LOGIC ---

    public async Task PublishPostAsync(string slug)
    {
        var existingLike = await _db.Likes.FirstOrDefaultAsync(x => x.Slug == slug);
        if (existingLike == null)
        {
            _db.Likes.Add(new Like { Slug = slug, LikesCount = 0 });
            await _db.SaveChangesAsync();
        }
    }

    public Task UnpublishPostAsync(string slug)
    {
        // Currently, no database changes needed for unpublish.
        // If you add a Blog table later, this is where you would set 'isPublished = false'.
        return Task.CompletedTask; 
    }
}