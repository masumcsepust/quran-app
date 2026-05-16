namespace quranapp.API.Entities;

public sealed class ImamPostReview
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public ImamHiringPost Post { get; set; } = null!;

    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; } // 1–5
    public string ReviewText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
