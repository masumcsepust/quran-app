using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class LessonCompletionRepository : ILessonCompletionRepository
{
    private readonly QuranAppDbContext _dbContext;

    public LessonCompletionRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsAsync(int userId, int contentId, CancellationToken cancellationToken)
    {
        return _dbContext.LessonCompletions
            .AnyAsync(x => x.UserId == userId && x.ContentId == contentId, cancellationToken);
    }

    public Task<List<int>> GetCompletedContentIdsAsync(int userId, CancellationToken cancellationToken)
    {
        return _dbContext.LessonCompletions
            .Where(x => x.UserId == userId)
            .Select(x => x.ContentId)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(LessonCompletion completion, CancellationToken cancellationToken)
    {
        await _dbContext.LessonCompletions.AddAsync(completion, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
