namespace quranapp.API.Entities;

public sealed class ImamPostReaction
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public ImamHiringPost Post { get; set; } = null!;

    public ReactionType Type { get; set; }

    // Browser-generated UUID stored in localStorage; used for toggle logic
    public string ClientId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum ReactionType { Like, Love, Pray, MashaAllah }
