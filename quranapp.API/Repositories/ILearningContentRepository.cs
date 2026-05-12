using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface ILearningContentRepository
{
    Task<LearningContent?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<List<LearningContent>> GetAllAsync(CancellationToken cancellationToken);
}
