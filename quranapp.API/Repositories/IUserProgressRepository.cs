using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface IUserProgressRepository
{
    Task<UserProgress?> GetByUserIdAsync(int userId, CancellationToken cancellationToken);

    Task AddAsync(UserProgress userProgress, CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
