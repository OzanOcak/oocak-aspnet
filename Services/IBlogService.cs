namespace oocak_aspnet.Services;

public interface IBlogService
{
    // Blog Likes
    Task<int> GetLikesCountAsync(string postId);
    Task<int> LikeBlogAsync(string postId);
    Task<int> UnlikeBlogAsync(string postId);
    
    // Blog Publishing
    Task PublishPostAsync(string slug);
    Task UnpublishPostAsync(string slug);
}