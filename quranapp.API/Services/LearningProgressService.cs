using quranapp.API.Entities;
using quranapp.API.Repositories;

namespace quranapp.API.Services;

public sealed class LearningProgressService : ILearningProgressService
{
    private readonly ILearningContentRepository _contentRepository;
    private readonly IProgressTrackRepository _progressTrackRepository;
    private readonly IUserProgressRepository _userProgressRepository;
    private readonly ILessonCompletionRepository _lessonCompletionRepository;

    public LearningProgressService(
        ILearningContentRepository contentRepository,
        IProgressTrackRepository progressTrackRepository,
        IUserProgressRepository userProgressRepository,
        ILessonCompletionRepository lessonCompletionRepository)
    {
        _contentRepository = contentRepository;
        _progressTrackRepository = progressTrackRepository;
        _userProgressRepository = userProgressRepository;
        _lessonCompletionRepository = lessonCompletionRepository;
    }

    public async Task<LessonCompletionResult> CompleteLessonAsync(
        int userId, int contentId, CancellationToken cancellationToken)
    {
        var content = await _contentRepository.GetByIdAsync(contentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Learning content {contentId} not found.");

        // ── Idempotency: return current stats if already completed ──────────
        var alreadyCompleted = await _lessonCompletionRepository
            .ExistsAsync(userId, contentId, cancellationToken);

        var track = await _progressTrackRepository.GetByUserIdAsync(userId, cancellationToken);
        var progress = await _userProgressRepository.GetByUserIdAsync(userId, cancellationToken);

        if (alreadyCompleted)
        {
            return new LessonCompletionResult(
                XpEarned: 0,
                TotalXp: track?.TotalXp ?? 0,
                CompletedLessonsCount: track?.CompletedLessonsCount ?? 0,
                CurrentStreakDays: progress?.CurrentStreakDays ?? 0);
        }

        // ── First completion: record it ────────────────────────────────────
        await _lessonCompletionRepository.AddAsync(
            new LessonCompletion { UserId = userId, ContentId = contentId, CompletedAt = DateTime.UtcNow },
            cancellationToken);

        // ── Update ProgressTrack (XP + lesson count) ───────────────────────
        if (track is null)
        {
            track = new ProgressTrack { UserId = userId };
            await _progressTrackRepository.AddAsync(track, cancellationToken);
        }

        track.TotalXp += content.RewardXp;
        track.CompletedLessonsCount++;

        // ── Automatically update the daily streak ───────────────────────────
        if (progress is null)
        {
            progress = new UserProgress { UserId = userId };
            await _userProgressRepository.AddAsync(progress, cancellationToken);
        }

        progress.RecordActivity(DateTime.UtcNow);

        // ── Single SaveChanges = single atomic transaction ──────────────────
        await _progressTrackRepository.SaveChangesAsync(cancellationToken);

        return new LessonCompletionResult(
            content.RewardXp,
            track.TotalXp,
            track.CompletedLessonsCount,
            progress.CurrentStreakDays);
    }

    public async Task<LearningStats> GetLearningStatsAsync(int userId, CancellationToken cancellationToken)
    {
        var track = await _progressTrackRepository.GetByUserIdAsync(userId, cancellationToken);

        return track is null
            ? new LearningStats(0, 0)
            : new LearningStats(track.TotalXp, track.CompletedLessonsCount);
    }

    public async Task<List<LessonItem>> GetLessonsAsync(int userId, string language, CancellationToken cancellationToken)
    {
        var allContent = await _contentRepository.GetAllAsync(cancellationToken);
        var completedIds = await _lessonCompletionRepository
            .GetCompletedContentIdsAsync(userId, cancellationToken);

        var completedSet = new HashSet<int>(completedIds);

        return allContent.Select(c => new LessonItem(
            c.Id,
            language == "bn" ? c.TitleBn : (language == "ar" ? c.TitleAr : c.Title),
            c.ArabicText,
            language == "bn" ? c.DescriptionBn : (language == "ar" ? c.DescriptionAr : c.Description),
            c.RewardXp,
            c.IsPremium,
            completedSet.Contains(c.Id)
        )).ToList();
    }
}
