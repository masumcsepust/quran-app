using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class LearningContentRepository : ILearningContentRepository
{
    private readonly QuranAppDbContext _dbContext;

    public LearningContentRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<LearningContent?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.LearningContents
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<List<LearningContent>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _dbContext.LearningContents
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
