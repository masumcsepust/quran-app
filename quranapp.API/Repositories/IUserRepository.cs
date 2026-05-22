using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);

    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken);

    Task<List<User>> GetAllAsync(CancellationToken cancellationToken);

    Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken cancellationToken);

    Task AddAsync(User user, CancellationToken cancellationToken);

    void Delete(User user);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
