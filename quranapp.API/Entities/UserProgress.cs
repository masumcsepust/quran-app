namespace quranapp.API.Entities;

public sealed class UserProgress
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CurrentStreakDays { get; set; }

    public DateTime? LastActivityDate { get; set; }

    // Domain method — encapsulates all streak logic in one place.
    // Call this whenever a learning event occurs; it is safe to call multiple
    // times on the same day (idempotent for today's date).
    public void RecordActivity(DateTime utcNow)
    {
        var today = utcNow.Date;

        if (LastActivityDate?.Date == today)
            return;

        var yesterday = today.AddDays(-1);

        CurrentStreakDays = LastActivityDate?.Date == yesterday
            ? CurrentStreakDays + 1
            : 1;

        LastActivityDate = today;
    }
}
