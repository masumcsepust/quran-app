namespace quranapp.API.Services;

public interface ILearningProgressService
{
    Task<LessonCompletionResult> CompleteLessonAsync(int userId, int contentId, CancellationToken cancellationToken);

    Task<LearningStats> GetLearningStatsAsync(int userId, CancellationToken cancellationToken);

    Task<List<LessonItem>> GetLessonsAsync(int userId, string language, CancellationToken cancellationToken);
}

public sealed record LessonCompletionResult(int XpEarned, int TotalXp, int CompletedLessonsCount, int CurrentStreakDays);

public sealed record LearningStats(int TotalXp, int CompletedLessonsCount);

public sealed record LessonItem(
    int Id,
    string Title,
    string ArabicText,
    string Description,
    int RewardXp,
    bool IsPremium,
    bool IsCompleted);
