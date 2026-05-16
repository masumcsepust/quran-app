namespace quranapp.API.Entities;

public sealed class ImamHiringPost
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string MosqueName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string? SalaryRange { get; set; }
    public string ContactEmail { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime PostedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ImamApplication> Applications { get; set; } = [];
    public ICollection<ImamPostComment> Comments { get; set; } = [];
    public ICollection<ImamPostReaction> Reactions { get; set; } = [];
    public ICollection<ImamPostReview> Reviews { get; set; } = [];
}
