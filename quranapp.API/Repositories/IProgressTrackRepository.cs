using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface IProgressTrackRepository
{
    Task<ProgressTrack?> GetByUserIdAsync(int userId, CancellationToken cancellationToken);

    Task AddAsync(ProgressTrack progressTrack, CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
