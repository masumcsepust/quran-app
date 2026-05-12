using quranapp.API.Repositories;

namespace quranapp.API.Services;

public sealed class QuranService : IQuranService
{
    private readonly ISurahRepository _surahRepository;

    public QuranService(ISurahRepository surahRepository)
    {
        _surahRepository = surahRepository;
    }

    public async Task<List<SurahListItem>> GetSurahsAsync(string language, CancellationToken cancellationToken)
    {
        var surahs = await _surahRepository.GetAllAsync(cancellationToken);

        return surahs.Select(s => new SurahListItem(
            s.Id,
            s.Number,
            s.ArabicName,
            s.NameTransliterated,
            language == "ar" ? s.ArabicName : (language == "bn" ? s.NameTranslationBn : s.NameTranslation),
            s.TotalAyahs,
            s.RevealationType,
            s.JuzNumber
        )).ToList();
    }

    public async Task<SurahDetail?> GetSurahWithAyahsAsync(int surahId, string language, CancellationToken cancellationToken)
    {
        var surah = await _surahRepository.GetByIdWithAyahsAsync(surahId, cancellationToken);

        if (surah is null) return null;

        var ayahs = surah.Ayahs
            .OrderBy(a => a.Number)
            .Select(a => new AyahItem(a.Number, a.ArabicText, a.ArabicHtml, language == "ar" ? a.ArabicText : (language == "bn" ? a.TranslationBn : a.Translation)))
            .ToList();

        return new SurahDetail(
            surah.Id,
            surah.Number,
            surah.ArabicName,
            surah.NameTransliterated,
            language == "ar" ? surah.ArabicName : (language == "bn" ? surah.NameTranslationBn : surah.NameTranslation),
            surah.TotalAyahs,
            surah.RevealationType,
            surah.JuzNumber,
            ayahs);
    }
}
