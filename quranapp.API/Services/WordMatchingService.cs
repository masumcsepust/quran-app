using System.Text.RegularExpressions;

namespace quranapp.API.Services;

public sealed record WordResult(int Index, string Expected, string Spoken, bool IsCorrect);
public sealed record VerificationResult(string Transcription, IReadOnlyList<WordResult> Results, bool AllCorrect);

public interface IWordMatchingService
{
    VerificationResult Compare(string transcription, string target);
}

public sealed class WordMatchingService : IWordMatchingService
{
    // Harakat (diacritics): U+064B–U+065F, superscript alef U+0670, Quranic annotations U+06D6–U+06DC, tatweel U+0640
    private static readonly Regex HarakatRegex = new(
        @"[ً-ٰٟۖ-ۜـ]",
        RegexOptions.Compiled);

    public VerificationResult Compare(string transcription, string target)
    {
        var spokenWords = transcription.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var targetWords  = target.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var results = new List<WordResult>(targetWords.Length);

        for (int i = 0; i < targetWords.Length; i++)
        {
            var expected  = targetWords[i];
            var spoken    = i < spokenWords.Length ? spokenWords[i] : string.Empty;
            var isCorrect = AreEquivalent(NormalizeArabic(expected), NormalizeArabic(spoken));
            results.Add(new WordResult(i, expected, spoken, isCorrect));
        }

        return new VerificationResult(transcription, results, results.All(r => r.IsCorrect));
    }

    // Allow small edit-distance for Whisper artefacts like trailing short vowels (الرحيمي vs الرحيم)
    private static bool AreEquivalent(string a, string b)
    {
        if (a == b) return true;
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;

        // Tolerance: 0 for very short words, 1 for medium, 2 for long
        int longer    = Math.Max(a.Length, b.Length);
        int tolerance = longer <= 3 ? 0 : longer <= 7 ? 1 : 2;

        return Levenshtein(a, b) <= tolerance;
    }

    private static int Levenshtein(string s, string t)
    {
        int m = s.Length, n = t.Length;
        var d = new int[m + 1, n + 1];
        for (int i = 0; i <= m; i++) d[i, 0] = i;
        for (int j = 0; j <= n; j++) d[0, j] = j;

        for (int i = 1; i <= m; i++)
        for (int j = 1; j <= n; j++)
        {
            int cost = s[i - 1] == t[j - 1] ? 0 : 1;
            d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
        }

        return d[m, n];
    }

    private static string NormalizeArabic(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        // Strip harakat so Whisper output (no diacritics) matches vowelled target
        text = HarakatRegex.Replace(text, string.Empty);

        // Normalise alef variants → bare alef; alef maqsura → ya; ta marbuta → ha
        text = text
            .Replace('آ', 'ا') // آ → ا
            .Replace('أ', 'ا') // أ → ا
            .Replace('إ', 'ا') // إ → ا
            .Replace('ٱ', 'ا') // ٱ (alef wasla) → ا
            .Replace('ى', 'ي') // ى (alef maqsura) → ي
            .Replace('ة', 'ه'); // ة (ta marbuta) → ه

        return text.Trim();
    }
}
