using oocak_aspnet.Models;

namespace oocak_aspnet.Services;

public interface ICommentService
{
    Task<Comment> CreateCommentAsync(string postId, string content, string? userId);
    Task<List<Comment>> GetCommentsByBlogIdAsync(string postId);
    Task<Comment?> GetCommentByIdAsync(int commentId);
    Task<Comment?> LikeCommentAsync(int commentId);
    Task<Comment?> UnlikeCommentAsync(int commentId);
    Task<bool> DeleteCommentAsync(int commentId);
    Task<bool> EditCommentAsync(int commentId, string content);
}