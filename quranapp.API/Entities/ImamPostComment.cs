namespace quranapp.API.Entities;

public sealed class ImamPostComment
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public ImamHiringPost Post { get; set; } = null!;

    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorEmail { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
