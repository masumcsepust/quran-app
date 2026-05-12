using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Repositories;

public sealed class SurahRepository : ISurahRepository
{
    private readonly QuranAppDbContext _dbContext;

    public SurahRepository(QuranAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Surah>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Surahs
            .OrderBy(s => s.Number)
            .ToListAsync(cancellationToken);
    }

    public Task<Surah?> GetByIdWithAyahsAsync(int id, CancellationToken cancellationToken)
    {
        return _dbContext.Surahs
            .Include(s => s.Ayahs.OrderBy(a => a.Number))
            .SingleOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}
