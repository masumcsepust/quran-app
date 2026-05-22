using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly QuranAppDbContext _dbContext;

    public UserRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .SingleOrDefaultAsync(x => x.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .AnyAsync(x => x.Email == email.ToLowerInvariant(), cancellationToken);
    }

    public Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .AnyAsync(x => x.Username == username, cancellationToken);
    }

    public Task<List<User>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken)
    {
        return _dbContext.Users
            .Where(u => u.Role == role)
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public void Delete(User user)
    {
        _dbContext.Users.Remove(user);
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
