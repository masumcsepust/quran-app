using System.Text.Json;
using MediatR;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;

namespace quranapp.API.Features.Pronunciation;

/// <summary>Query — fetches one ArabicLetter by Id and projects it to LetterPronunciationDto.</summary>
public sealed record GetLetterPronunciationQuery(int Id) : IRequest<LetterPronunciationDto?>;

public sealed class GetLetterPronunciationHandler
    : IRequestHandler<GetLetterPronunciationQuery, LetterPronunciationDto?>
{
    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly QuranAppDbContext _db;

    public GetLetterPronunciationHandler(QuranAppDbContext db) => _db = db;

    public async Task<LetterPronunciationDto?> Handle(
        GetLetterPronunciationQuery request,
        CancellationToken cancellationToken)
    {
        var letter = await _db.ArabicLetters
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == request.Id, cancellationToken);

        if (letter is null) return null;

        // Deserialize the jsonb column into a typed list
        var visemes = JsonSerializer.Deserialize<List<VisemeDto>>(
            letter.VisemeTimelineJson, _jsonOpts) ?? [];

        return new LetterPronunciationDto(
            letter.Id,
            letter.LetterName,
            letter.ArabicChar,
            letter.AudioUrl,
            visemes);
    }
}
