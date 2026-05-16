namespace quranapp.API.Entities;

public sealed class ArabicLetter
{
    public int    Id                  { get; set; }
    public string LetterName          { get; set; } = string.Empty;
    public string ArabicChar          { get; set; } = string.Empty;
    public string AudioUrl            { get; set; } = string.Empty;

    /// <summary>Stored as PostgreSQL jsonb — deserialized to List&lt;VisemeDto&gt; in the query handler.</summary>
    public string VisemeTimelineJson  { get; set; } = "[]";
}
