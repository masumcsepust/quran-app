namespace quranapp.API.Entities;

public sealed class Surah
{
    public int Id { get; set; }

    public int Number { get; set; }

    public string ArabicName { get; set; } = string.Empty;

    public string NameTransliterated { get; set; } = string.Empty;

    public string NameTranslation { get; set; } = string.Empty;
    public string NameTranslationBn { get; set; } = string.Empty;

    public int TotalAyahs { get; set; }

    public string RevealationType { get; set; } = string.Empty;

    public int JuzNumber { get; set; }

    public ICollection<Ayah> Ayahs { get; set; } = [];
}
