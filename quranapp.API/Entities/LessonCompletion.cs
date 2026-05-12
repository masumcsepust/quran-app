namespace quranapp.API.Entities;

public sealed class LessonCompletion
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ContentId { get; set; }

    public DateTime CompletedAt { get; set; }
}
