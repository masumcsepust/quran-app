using System.Text.Json;
using quranapp.API.Repositories;
using StackExchange.Redis;

namespace quranapp.API.Services;

public sealed class QuranService : IQuranService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromHours(1);

    private readonly ISurahRepository _surahRepository;
    private readonly IDatabase _cache;

    public QuranService(ISurahRepository surahRepository, IConnectionMultiplexer redis)
    {
        _surahRepository = surahRepository;
        _cache = redis.GetDatabase();
    }

    public async Task<List<SurahListItem>> GetSurahsAsync(string language, CancellationToken cancellationToken)
    {
        var key = $"quran:surahs:{language}";
        var cached = await _cache.StringGetAsync(key);
        if (cached.HasValue)
            return JsonSerializer.Deserialize<List<SurahListItem>>((string)cached!)!;

        var surahs = await _surahRepository.GetAllAsync(cancellationToken);

        var result = surahs.Select(s => new SurahListItem(
            s.Id,
            s.Number,
            s.ArabicName,
            s.NameTransliterated,
            language == "ar" ? s.ArabicName : (language == "bn" ? s.NameTranslationBn : s.NameTranslation),
            s.TotalAyahs,
            s.RevealationType,
            s.JuzNumber
        )).ToList();

        await _cache.StringSetAsync(key, JsonSerializer.Serialize(result), CacheTtl);
        return result;
    }

    public async Task<SurahDetail?> GetSurahWithAyahsAsync(int surahId, string language, CancellationToken cancellationToken)
    {
        var key = $"quran:surah:{surahId}:{language}";
        var cached = await _cache.StringGetAsync(key);
        if (cached.HasValue)
            return JsonSerializer.Deserialize<SurahDetail>((string)cached!);

        var surah = await _surahRepository.GetByIdWithAyahsAsync(surahId, cancellationToken);

        if (surah is null) return null;

        var ayahs = surah.Ayahs
            .OrderBy(a => a.Number)
            .Select(a => new AyahItem(a.Number, a.ArabicText, a.ArabicHtml, language == "ar" ? a.ArabicText : (language == "bn" ? a.TranslationBn : a.Translation)))
            .ToList();

        var result = new SurahDetail(
            surah.Id,
            surah.Number,
            surah.ArabicName,
            surah.NameTransliterated,
            language == "ar" ? surah.ArabicName : (language == "bn" ? surah.NameTranslationBn : surah.NameTranslation),
            surah.TotalAyahs,
            surah.RevealationType,
            surah.JuzNumber,
            ayahs);

        await _cache.StringSetAsync(key, JsonSerializer.Serialize(result), CacheTtl);
        return result;
    }
}
