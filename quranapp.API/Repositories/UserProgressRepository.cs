using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class UserProgressRepository : IUserProgressRepository
{
    private readonly QuranAppDbContext _dbContext;

    public UserProgressRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserProgress?> GetByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        return _dbContext.UserProgressItems
            .SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }

    public async Task AddAsync(UserProgress userProgress, CancellationToken cancellationToken)
    {
        await _dbContext.UserProgressItems.AddAsync(userProgress, cancellationToken);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
