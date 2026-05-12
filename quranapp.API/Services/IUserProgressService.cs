namespace quranapp.API.Services;

public interface IUserProgressService
{
    Task<ProgressSummary> GetSummaryAsync(int userId, CancellationToken cancellationToken);

    Task<int> RecordActivityAsync(int userId, CancellationToken cancellationToken);
}

public sealed record ProgressSummary(int CurrentStreakDays, bool IsActivityRecordedToday);
