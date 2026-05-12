using quranapp.API.Repositories;

namespace quranapp.API.Services;

public sealed class ProfileService : IProfileService
{
    private readonly IUserRepository _userRepository;
    private readonly IProgressTrackRepository _progressTrackRepository;
    private readonly IUserProgressRepository _userProgressRepository;

    // All 12 badge definitions — earned status is computed from live progress.
    private static readonly BadgeDefinition[] BadgeDefinitions =
    [
        new(1,  "🌙", "First Week",     "Complete 7 daily sessions",       (xp, streak, lessons) => lessons >= 7),
        new(2,  "⭐", "Qaida Complete", "Finish all Qaida lessons",         (xp, streak, lessons) => lessons >= 5),
        new(3,  "🔥", "14-Day Streak",  "14 consecutive days",              (xp, streak, lessons) => streak >= 14),
        new(4,  "📖", "100 Ayahs",      "Read 100 ayahs",                   (xp, streak, lessons) => xp >= 100),
        new(5,  "🕌", "Al-Fatiha",      "Complete Surah Al-Fatiha",         (xp, streak, lessons) => lessons >= 1),
        new(6,  "💎", "30-Day Streak",  "30 consecutive days",              (xp, streak, lessons) => streak >= 30),
        new(7,  "🎓", "Tajweed Master", "Complete all Tajweed lessons",     (xp, streak, lessons) => lessons >= 5),
        new(8,  "🌟", "500 Ayahs",      "Read 500 ayahs",                   (xp, streak, lessons) => xp >= 500),
        new(9,  "📿", "Daily Dhikr",    "7 days of remembrance",            (xp, streak, lessons) => streak >= 7),
        new(10, "🏅", "Top Reciter",    "Reach 1000 XP",                    (xp, streak, lessons) => xp >= 1000),
        new(11, "🤲", "Juz Complete",   "Read full Juz 1",                  (xp, streak, lessons) => lessons >= 3),
        new(12, "☀️", "Morning Reader", "10 morning sessions",              (xp, streak, lessons) => lessons >= 10)
    ];

    public ProfileService(
        IUserRepository userRepository,
        IProgressTrackRepository progressTrackRepository,
        IUserProgressRepository userProgressRepository)
    {
        _userRepository = userRepository;
        _progressTrackRepository = progressTrackRepository;
        _userProgressRepository = userProgressRepository;
    }

    public async Task<UserProfile?> GetProfileAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null) return null;

        var track = await _progressTrackRepository.GetByUserIdAsync(userId, cancellationToken);
        var progress = await _userProgressRepository.GetByUserIdAsync(userId, cancellationToken);

        var totalXp = track?.TotalXp ?? 0;
        var completedLessons = track?.CompletedLessonsCount ?? 0;
        var streak = progress?.CurrentStreakDays ?? 0;

        var level = totalXp switch
        {
            >= 500 => "Advanced Reciter",
            >= 200 => "Intermediate Reciter",
            >= 50  => "Beginner Reciter",
            _      => "New Learner"
        };

        var badges = BadgeDefinitions
            .Select(b => new BadgeItem(b.Id, b.Icon, b.Label, b.Condition,
                b.EarnedFn(totalXp, streak, completedLessons)))
            .ToList();

        return new UserProfile(
            user.Username,
            user.Email,
            level,
            totalXp,
            streak,
            completedLessons,
            badges);
    }

    private sealed record BadgeDefinition(
        int Id,
        string Icon,
        string Label,
        string Condition,
        Func<int, int, int, bool> EarnedFn);
}
