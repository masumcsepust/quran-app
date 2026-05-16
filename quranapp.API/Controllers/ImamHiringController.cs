using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Entities;
using quranapp.API.Repositories;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/imam-hiring")]
public sealed class ImamHiringController : ControllerBase
{
    private readonly IImamHiringRepository _repo;
    public ImamHiringController(IImamHiringRepository repo) => _repo = repo;

    // ── Posts (public) ────────────────────────────────────────────────────

    [HttpGet("posts")]
    public async Task<ActionResult<List<PostSummaryResponse>>> GetPosts(CancellationToken ct)
    {
        var posts = await _repo.GetActivePostsAsync(ct);
        var result = new List<PostSummaryResponse>();
        foreach (var p in posts)
        {
            var counts = await _repo.GetReactionCountsAsync(p.Id, ct);
            var reviews = await _repo.GetReviewsAsync(p.Id, ct);
            var commentCount = (await _repo.GetCommentsAsync(p.Id, ct)).Count;
            var avgRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0.0;
            result.Add(new PostSummaryResponse(
                p.Id, p.Title, p.MosqueName, p.City, p.Country,
                p.SalaryRange, p.PostedAt, counts, Math.Round(avgRating, 1),
                reviews.Count, commentCount));
        }
        return Ok(result);
    }

    [HttpGet("posts/{id:int}")]
    public async Task<ActionResult<PostDetailResponse>> GetPost(int id, CancellationToken ct)
    {
        var p = await _repo.GetByIdAsync(id, ct);
        if (p is null) return NotFound();
        var counts = await _repo.GetReactionCountsAsync(id, ct);
        var reviews = await _repo.GetReviewsAsync(id, ct);
        var avgRating = reviews.Count > 0 ? reviews.Average(r => r.Rating) : 0.0;
        return Ok(new PostDetailResponse(
            p.Id, p.Title, p.MosqueName, p.City, p.Country,
            p.Description, p.Requirements, p.SalaryRange, p.ContactEmail, p.PostedAt,
            counts, Math.Round(avgRating, 1), reviews.Count));
    }

    // ── Apply (public) ────────────────────────────────────────────────────

    [HttpPost("posts/{id:int}/apply")]
    public async Task<ActionResult<ApplyResponse>> Apply(
        int id, [FromBody] ApplyRequest req, CancellationToken ct)
    {
        var post = await _repo.GetByIdAsync(id, ct);
        if (post is null) return NotFound(new { error = "Job post not found." });
        var saved = await _repo.ApplyAsync(new ImamApplication
        {
            PostId = id,
            ApplicantName = req.ApplicantName,
            ApplicantEmail = req.ApplicantEmail,
            Phone = req.Phone,
            CoverLetter = req.CoverLetter,
            AppliedAt = DateTime.UtcNow
        }, ct);
        return Ok(new ApplyResponse(saved.Id, "Application submitted successfully."));
    }

    // ── Comments (public read/write) ──────────────────────────────────────

    [HttpGet("posts/{id:int}/comments")]
    public async Task<ActionResult<List<CommentResponse>>> GetComments(int id, CancellationToken ct)
    {
        var comments = await _repo.GetCommentsAsync(id, ct);
        return Ok(comments.Select(c => new CommentResponse(
            c.Id, c.AuthorName, c.Content, c.CreatedAt)));
    }

    [HttpPost("posts/{id:int}/comments")]
    public async Task<ActionResult<CommentResponse>> AddComment(
        int id, [FromBody] AddCommentRequest req, CancellationToken ct)
    {
        var post = await _repo.GetByIdAsync(id, ct);
        if (post is null) return NotFound();
        var saved = await _repo.AddCommentAsync(new ImamPostComment
        {
            PostId = id,
            AuthorName = req.AuthorName,
            AuthorEmail = req.AuthorEmail,
            Content = req.Content,
            CreatedAt = DateTime.UtcNow
        }, ct);
        return Ok(new CommentResponse(saved.Id, saved.AuthorName, saved.Content, saved.CreatedAt));
    }

    [HttpDelete("comments/{commentId:int}")]
    [Authorize]
    public async Task<IActionResult> DeleteComment(int commentId, CancellationToken ct)
    {
        var deleted = await _repo.DeleteCommentAsync(commentId, ct);
        return deleted ? NoContent() : NotFound();
    }

    // ── Reactions (public) ────────────────────────────────────────────────

    [HttpGet("posts/{id:int}/reactions")]
    public async Task<ActionResult<ReactionsResponse>> GetReactions(
        int id, [FromQuery] string? clientId, CancellationToken ct)
    {
        var counts = await _repo.GetReactionCountsAsync(id, ct);
        var mine = clientId is not null
            ? await _repo.GetClientReactionsAsync(id, clientId, ct)
            : [];
        return Ok(new ReactionsResponse(counts, mine));
    }

    [HttpPost("posts/{id:int}/reactions")]
    public async Task<ActionResult<ReactionsResponse>> ToggleReaction(
        int id, [FromBody] ToggleReactionRequest req, CancellationToken ct)
    {
        var post = await _repo.GetByIdAsync(id, ct);
        if (post is null) return NotFound();
        if (!Enum.TryParse<ReactionType>(req.Type, true, out var reactionType))
            return BadRequest(new { error = "Invalid reaction type." });

        await _repo.ToggleReactionAsync(id, req.ClientId, reactionType, ct);

        var counts = await _repo.GetReactionCountsAsync(id, ct);
        var mine = await _repo.GetClientReactionsAsync(id, req.ClientId, ct);
        return Ok(new ReactionsResponse(counts, mine));
    }

    // ── Reviews (public) ──────────────────────────────────────────────────

    [HttpGet("posts/{id:int}/reviews")]
    public async Task<ActionResult<ReviewsResponse>> GetReviews(int id, CancellationToken ct)
    {
        var reviews = await _repo.GetReviewsAsync(id, ct);
        var avg = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0.0;
        return Ok(new ReviewsResponse(avg, reviews.Count,
            reviews.Select(r => new ReviewItem(r.Id, r.ReviewerName, r.Rating, r.ReviewText, r.CreatedAt)).ToList()));
    }

    [HttpPost("posts/{id:int}/reviews")]
    public async Task<ActionResult<ReviewItem>> AddReview(
        int id, [FromBody] AddReviewRequest req, CancellationToken ct)
    {
        var post = await _repo.GetByIdAsync(id, ct);
        if (post is null) return NotFound();
        if (req.Rating is < 1 or > 5)
            return BadRequest(new { error = "Rating must be between 1 and 5." });

        var saved = await _repo.AddReviewAsync(new ImamPostReview
        {
            PostId = id,
            ReviewerName = req.ReviewerName,
            Rating = req.Rating,
            ReviewText = req.ReviewText,
            CreatedAt = DateTime.UtcNow
        }, ct);
        return Ok(new ReviewItem(saved.Id, saved.ReviewerName, saved.Rating, saved.ReviewText, saved.CreatedAt));
    }

    // ── Admin CRUD (auth required) ─────────────────────────────────────────

    [HttpPost("posts")]
    [Authorize]
    public async Task<ActionResult<PostDetailResponse>> CreatePost(
        [FromBody] CreatePostRequest req, CancellationToken ct)
    {
        var created = await _repo.CreatePostAsync(new ImamHiringPost
        {
            Title = req.Title, MosqueName = req.MosqueName,
            City = req.City, Country = req.Country,
            Description = req.Description, Requirements = req.Requirements,
            SalaryRange = req.SalaryRange, ContactEmail = req.ContactEmail,
            PostedAt = DateTime.UtcNow
        }, ct);
        return CreatedAtAction(nameof(GetPost), new { id = created.Id },
            new PostDetailResponse(created.Id, created.Title, created.MosqueName,
                created.City, created.Country, created.Description, created.Requirements,
                created.SalaryRange, created.ContactEmail, created.PostedAt,
                new Dictionary<string, int>(), 0.0, 0));
    }

    [HttpPut("posts/{id:int}")]
    [Authorize]
    public async Task<ActionResult<PostDetailResponse>> UpdatePost(
        int id, [FromBody] CreatePostRequest req, CancellationToken ct)
    {
        var result = await _repo.UpdatePostAsync(id, new ImamHiringPost
        {
            Title = req.Title, MosqueName = req.MosqueName,
            City = req.City, Country = req.Country,
            Description = req.Description, Requirements = req.Requirements,
            SalaryRange = req.SalaryRange, ContactEmail = req.ContactEmail,
            IsActive = req.IsActive ?? true
        }, ct);
        if (result is null) return NotFound();
        var counts = await _repo.GetReactionCountsAsync(id, ct);
        var reviews = await _repo.GetReviewsAsync(id, ct);
        var avg = reviews.Count > 0 ? Math.Round(reviews.Average(r => r.Rating), 1) : 0.0;
        return Ok(new PostDetailResponse(result.Id, result.Title, result.MosqueName,
            result.City, result.Country, result.Description, result.Requirements,
            result.SalaryRange, result.ContactEmail, result.PostedAt, counts, avg, reviews.Count));
    }

    [HttpDelete("posts/{id:int}")]
    [Authorize]
    public async Task<IActionResult> DeletePost(int id, CancellationToken ct)
    {
        var deleted = await _repo.DeletePostAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("posts/{id:int}/applications")]
    [Authorize]
    public async Task<ActionResult<List<ApplicationResponse>>> GetApplications(int id, CancellationToken ct)
    {
        var apps = await _repo.GetApplicationsForPostAsync(id, ct);
        return Ok(apps.Select(a => new ApplicationResponse(
            a.Id, a.ApplicantName, a.ApplicantEmail,
            a.Phone, a.CoverLetter, a.Status.ToString(), a.AppliedAt)));
    }
}

// ── DTOs ──────────────────────────────────────────────────────────────────

public sealed record PostSummaryResponse(
    int Id, string Title, string MosqueName, string City, string Country,
    string? SalaryRange, DateTime PostedAt,
    Dictionary<string, int> ReactionCounts,
    double AverageRating, int ReviewCount, int CommentCount);

public sealed record PostDetailResponse(
    int Id, string Title, string MosqueName, string City, string Country,
    string Description, string Requirements, string? SalaryRange,
    string ContactEmail, DateTime PostedAt,
    Dictionary<string, int> ReactionCounts,
    double AverageRating, int ReviewCount);

public sealed record CreatePostRequest(
    string Title, string MosqueName, string City, string Country,
    string Description, string Requirements,
    string? SalaryRange, string ContactEmail, bool? IsActive = true);

public sealed record ApplyRequest(
    string ApplicantName, string ApplicantEmail, string? Phone, string CoverLetter);

public sealed record ApplyResponse(int ApplicationId, string Message);

public sealed record ApplicationResponse(
    int Id, string ApplicantName, string ApplicantEmail,
    string? Phone, string CoverLetter, string Status, DateTime AppliedAt);

public sealed record AddCommentRequest(
    string AuthorName, string? AuthorEmail, string Content);

public sealed record CommentResponse(
    int Id, string AuthorName, string Content, DateTime CreatedAt);

public sealed record ToggleReactionRequest(string ClientId, string Type);

public sealed record ReactionsResponse(
    Dictionary<string, int> Counts, List<string> MyReactions);

public sealed record AddReviewRequest(
    string ReviewerName, int Rating, string ReviewText);

public sealed record ReviewItem(
    int Id, string ReviewerName, int Rating, string ReviewText, DateTime CreatedAt);

public sealed record ReviewsResponse(
    double AverageRating, int TotalCount, List<ReviewItem> Items);
