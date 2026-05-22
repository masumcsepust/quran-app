using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Controllers;
using quranapp.API.Data;
using StackExchange.Redis;

namespace quranapp.API.Services;

public interface ISurahCacheService
{
    Task<List<AyahDto>> GetAyahsAsync(int surahId, CancellationToken ct = default);
    Task InvalidateAsync(int surahId);
}

public sealed class SurahCacheService : ISurahCacheService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(1);

    private readonly IDatabase _db;
    private readonly IServiceScopeFactory _scopeFactory;

    public SurahCacheService(IConnectionMultiplexer redis, IServiceScopeFactory scopeFactory)
    {
        _db = redis.GetDatabase();
        _scopeFactory = scopeFactory;
    }

    public async Task<List<AyahDto>> GetAyahsAsync(int surahId, CancellationToken ct = default)
    {
        var key = CacheKey(surahId);
        var cached = await _db.StringGetAsync(key);
        if (cached.HasValue)
            return JsonSerializer.Deserialize<List<AyahDto>>((string)cached!)!;

        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<QuranAppDbContext>();

        var ayahs = await db.Ayahs
            .AsNoTracking()
            .Where(a => a.SurahId == surahId)
            .OrderBy(a => a.Number)
            .Select(a => new AyahDto(a.Id, a.SurahId, a.Number, a.ArabicText, a.ArabicHtml, a.Translation, a.TranslationBn))
            .ToListAsync(ct);

        if (ayahs.Count > 0)
            await _db.StringSetAsync(key, JsonSerializer.Serialize(ayahs), CacheTtl);

        return ayahs;
    }

    public Task InvalidateAsync(int surahId) => _db.KeyDeleteAsync(CacheKey(surahId));

    private static string CacheKey(int surahId) => $"surah:cache:{surahId}:ayahs";
}
