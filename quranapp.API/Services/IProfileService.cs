namespace quranapp.API.Services;

public interface IProfileService
{
    Task<UserProfile?> GetProfileAsync(int userId, CancellationToken cancellationToken);
}

public sealed record BadgeItem(
    int Id,
    string Icon,
    string Label,
    string Condition,
    bool Earned);

public sealed record UserProfile(
    string Username,
    string Email,
    string UserLevel,
    int TotalXp,
    int CurrentStreak,
    int CompletedLessonsCount,
    List<BadgeItem> Badges);
