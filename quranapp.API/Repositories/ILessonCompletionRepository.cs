using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface ILessonCompletionRepository
{
    Task<bool> ExistsAsync(int userId, int contentId, CancellationToken cancellationToken);

    Task<List<int>> GetCompletedContentIdsAsync(int userId, CancellationToken cancellationToken);

    Task AddAsync(LessonCompletion completion, CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
