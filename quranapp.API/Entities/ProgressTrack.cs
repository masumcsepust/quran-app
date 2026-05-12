namespace quranapp.API.Entities;

public sealed class ProgressTrack
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int TotalXp { get; set; }

    public int CompletedLessonsCount { get; set; }
}
