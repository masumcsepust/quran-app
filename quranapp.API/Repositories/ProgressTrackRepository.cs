using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class ProgressTrackRepository : IProgressTrackRepository
{
    private readonly QuranAppDbContext _dbContext;

    public ProgressTrackRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<ProgressTrack?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return _dbContext.ProgressTracks
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(ProgressTrack progressTrack, CancellationToken cancellationToken)
    {
        await _dbContext.ProgressTracks.AddAsync(progressTrack, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
