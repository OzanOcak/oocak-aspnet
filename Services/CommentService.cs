using Microsoft.EntityFrameworkCore;
using oocak_aspnet.Data;
using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public class CommentService : ICommentService
{
    private readonly AppDbContext _db;

    public CommentService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Comment> CreateCommentAsync(string postId, string content, string? userId)
    {
        var comment = new Comment
        {
            Content = content,
            UserId = userId ?? "guest-user",
            BlogId = postId,
            LikeCount = 0,
            CreatedAt = DateTime.UtcNow
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();
        return comment;
    }

    public async Task<List<Comment>> GetCommentsByBlogIdAsync(string postId)
    {
        return await _db.Comments
            .Where(c => c.BlogId == postId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

     public async Task<Comment?> GetCommentByIdAsync(int commentId)
    {
        return await _db.Comments.FindAsync(commentId);
    }

    public async Task<Comment?> LikeCommentAsync(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return null;

        comment.LikeCount++;
        await _db.SaveChangesAsync();
        return comment;
    }

    public async Task<Comment?> UnlikeCommentAsync(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return null;

        if (comment.LikeCount > 0)
        {
            comment.LikeCount--;
            await _db.SaveChangesAsync();
        }
        return comment;
    }

    public async Task<bool> DeleteCommentAsync(int commentId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return false;

        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EditCommentAsync(int commentId, string content)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return false;

        comment.Content = content;
        await _db.SaveChangesAsync();
        return true;
    }
}