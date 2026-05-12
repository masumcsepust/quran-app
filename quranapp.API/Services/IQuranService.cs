namespace quranapp.API.Services;

public interface IQuranService
{
    Task<List<SurahListItem>> GetSurahsAsync(string language, CancellationToken cancellationToken);

    Task<SurahDetail?> GetSurahWithAyahsAsync(int surahId, string language, CancellationToken cancellationToken);
}

public sealed record SurahListItem(
    int Id,
    int Number,
    string ArabicName,
    string NameTransliterated,
    string NameTranslation,
    int TotalAyahs,
    string RevealationType,
    int JuzNumber);

public sealed record AyahItem(
    int Number,
    string ArabicText,
    string ArabicHtml,
    string Translation);

public sealed record SurahDetail(
    int SurahId,
    int Number,
    string ArabicName,
    string NameTransliterated,
    string NameTranslation,
    int TotalAyahs,
    string RevealationType,
    int JuzNumber,
    List<AyahItem> Ayahs);
