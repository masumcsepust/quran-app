using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface IImamHiringRepository
{
    // Posts
    Task<List<ImamHiringPost>> GetActivePostsAsync(CancellationToken ct);
    Task<ImamHiringPost?> GetByIdAsync(int id, CancellationToken ct);
    Task<ImamHiringPost> CreatePostAsync(ImamHiringPost post, CancellationToken ct);
    Task<ImamHiringPost?> UpdatePostAsync(int id, ImamHiringPost updated, CancellationToken ct);
    Task<bool> DeletePostAsync(int id, CancellationToken ct);

    // Applications
    Task<ImamApplication> ApplyAsync(ImamApplication application, CancellationToken ct);
    Task<List<ImamApplication>> GetApplicationsForPostAsync(int postId, CancellationToken ct);

    // Comments
    Task<List<ImamPostComment>> GetCommentsAsync(int postId, CancellationToken ct);
    Task<ImamPostComment> AddCommentAsync(ImamPostComment comment, CancellationToken ct);
    Task<bool> DeleteCommentAsync(int commentId, CancellationToken ct);

    // Reactions
    Task<Dictionary<string, int>> GetReactionCountsAsync(int postId, CancellationToken ct);
    Task<List<string>> GetClientReactionsAsync(int postId, string clientId, CancellationToken ct);
    Task ToggleReactionAsync(int postId, string clientId, ReactionType type, CancellationToken ct);

    // Reviews
    Task<List<ImamPostReview>> GetReviewsAsync(int postId, CancellationToken ct);
    Task<ImamPostReview> AddReviewAsync(ImamPostReview review, CancellationToken ct);
}
