using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class ImamHiringRepository : IImamHiringRepository
{
    private readonly QuranAppDbContext _db;
    public ImamHiringRepository(QuranAppDbContext db) => _db = db;

    // ── Posts ──────────────────────────────────────────────────────────────
    public Task<List<ImamHiringPost>> GetActivePostsAsync(CancellationToken ct) =>
        _db.ImamHiringPosts
           .Where(p => p.IsActive)
           .OrderByDescending(p => p.PostedAt)
           .ToListAsync(ct);

    public Task<ImamHiringPost?> GetByIdAsync(int id, CancellationToken ct) =>
        _db.ImamHiringPosts.FindAsync([id], ct).AsTask();

    public async Task<ImamHiringPost> CreatePostAsync(ImamHiringPost post, CancellationToken ct)
    {
        _db.ImamHiringPosts.Add(post);
        await _db.SaveChangesAsync(ct);
        return post;
    }

    public async Task<ImamHiringPost?> UpdatePostAsync(int id, ImamHiringPost updated, CancellationToken ct)
    {
        var existing = await _db.ImamHiringPosts.FindAsync([id], ct);
        if (existing is null) return null;
        existing.Title = updated.Title;
        existing.MosqueName = updated.MosqueName;
        existing.City = updated.City;
        existing.Country = updated.Country;
        existing.Description = updated.Description;
        existing.Requirements = updated.Requirements;
        existing.SalaryRange = updated.SalaryRange;
        existing.ContactEmail = updated.ContactEmail;
        existing.IsActive = updated.IsActive;
        await _db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task<bool> DeletePostAsync(int id, CancellationToken ct)
    {
        var post = await _db.ImamHiringPosts.FindAsync([id], ct);
        if (post is null) return false;
        _db.ImamHiringPosts.Remove(post);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    // ── Applications ───────────────────────────────────────────────────────
    public async Task<ImamApplication> ApplyAsync(ImamApplication application, CancellationToken ct)
    {
        _db.ImamApplications.Add(application);
        await _db.SaveChangesAsync(ct);
        return application;
    }

    public Task<List<ImamApplication>> GetApplicationsForPostAsync(int postId, CancellationToken ct) =>
        _db.ImamApplications
           .Where(a => a.PostId == postId)
           .OrderByDescending(a => a.AppliedAt)
           .ToListAsync(ct);

    // ── Comments ───────────────────────────────────────────────────────────
    public Task<List<ImamPostComment>> GetCommentsAsync(int postId, CancellationToken ct) =>
        _db.ImamPostComments
           .Where(c => c.PostId == postId)
           .OrderBy(c => c.CreatedAt)
           .ToListAsync(ct);

    public async Task<ImamPostComment> AddCommentAsync(ImamPostComment comment, CancellationToken ct)
    {
        _db.ImamPostComments.Add(comment);
        await _db.SaveChangesAsync(ct);
        return comment;
    }

    public async Task<bool> DeleteCommentAsync(int commentId, CancellationToken ct)
    {
        var comment = await _db.ImamPostComments.FindAsync([commentId], ct);
        if (comment is null) return false;
        _db.ImamPostComments.Remove(comment);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    // ── Reactions ──────────────────────────────────────────────────────────
    public async Task<Dictionary<string, int>> GetReactionCountsAsync(int postId, CancellationToken ct)
    {
        var counts = await _db.ImamPostReactions
            .Where(r => r.PostId == postId)
            .GroupBy(r => r.Type)
            .Select(g => new { Type = g.Key.ToString(), Count = g.Count() })
            .ToListAsync(ct);

        return counts.ToDictionary(x => x.Type, x => x.Count);
    }

    public async Task<List<string>> GetClientReactionsAsync(int postId, string clientId, CancellationToken ct) =>
        (await _db.ImamPostReactions
            .Where(r => r.PostId == postId && r.ClientId == clientId)
            .Select(r => r.Type.ToString())
            .ToListAsync(ct));

    public async Task ToggleReactionAsync(int postId, string clientId, ReactionType type, CancellationToken ct)
    {
        var existing = await _db.ImamPostReactions
            .FirstOrDefaultAsync(r => r.PostId == postId && r.ClientId == clientId && r.Type == type, ct);

        if (existing is not null)
            _db.ImamPostReactions.Remove(existing);
        else
            _db.ImamPostReactions.Add(new ImamPostReaction
            {
                PostId = postId, ClientId = clientId, Type = type, CreatedAt = DateTime.UtcNow
            });

        await _db.SaveChangesAsync(ct);
    }

    // ── Reviews ────────────────────────────────────────────────────────────
    public Task<List<ImamPostReview>> GetReviewsAsync(int postId, CancellationToken ct) =>
        _db.ImamPostReviews
           .Where(r => r.PostId == postId)
           .OrderByDescending(r => r.CreatedAt)
           .ToListAsync(ct);

    public async Task<ImamPostReview> AddReviewAsync(ImamPostReview review, CancellationToken ct)
    {
        _db.ImamPostReviews.Add(review);
        await _db.SaveChangesAsync(ct);
        return review;
    }
}
