namespace quranapp.API.Entities;

public sealed class Ayah
{
    public int Id { get; set; }

    public int SurahId { get; set; }

    public int Number { get; set; }

    public string ArabicText { get; set; } = string.Empty;

    public string ArabicHtml { get; set; } = string.Empty;

    public string Translation { get; set; } = string.Empty;
    public string TranslationBn { get; set; } = string.Empty;

    public Surah Surah { get; set; } = null!;
    public ICollection<Word>? Words {get;set;}
}
