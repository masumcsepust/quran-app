using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public interface ISurahRepository
{
    Task<List<Surah>> GetAllAsync(CancellationToken cancellationToken);

    Task<Surah?> GetByIdWithAyahsAsync(int id, CancellationToken cancellationToken);
}
