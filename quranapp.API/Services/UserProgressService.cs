using quranapp.API.Entities;
using quranapp.API.Repositories;

namespace quranapp.API.Services;

public sealed class UserProgressService : IUserProgressService
{
    private readonly IUserProgressRepository _repository;

    public UserProgressService(IUserProgressRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProgressSummary> GetSummaryAsync(int userId, CancellationToken cancellationToken)
    {
        var progress = await _repository.GetByUserIdAsync(userId, cancellationToken);

        if (progress is null)
            return new ProgressSummary(0, false);

        var isRecordedToday = progress.LastActivityDate?.Date == DateTime.UtcNow.Date;

        return new ProgressSummary(progress.CurrentStreakDays, isRecordedToday);
    }

    public async Task<int> RecordActivityAsync(int userId, CancellationToken cancellationToken)
    {
        var progress = await _repository.GetByUserIdAsync(userId, cancellationToken);

        if (progress is null)
        {
            progress = new UserProgress { UserId = userId };
            await _repository.AddAsync(progress, cancellationToken);
        }

        progress.RecordActivity(DateTime.UtcNow);

        await _repository.SaveChangesAsync(cancellationToken);

        return progress.CurrentStreakDays;
    }
}
