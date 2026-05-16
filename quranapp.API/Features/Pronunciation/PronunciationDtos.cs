namespace quranapp.API.Features.Pronunciation;

/// <summary>A single viseme frame from the Rhubarb-style JSON timeline.</summary>
public sealed record VisemeDto(
    double Start,
    double End,
    string Mouth);

/// <summary>Full pronunciation payload returned to the client.</summary>
public sealed record LetterPronunciationDto(
    int              Id,
    string           LetterName,
    string           ArabicChar,
    string           AudioUrl,
    List<VisemeDto>  VisemeTimeline);
