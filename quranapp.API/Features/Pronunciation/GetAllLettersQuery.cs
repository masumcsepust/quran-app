using MediatR;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;

namespace quranapp.API.Features.Pronunciation;

public sealed record LetterSummaryDto(int Id, string LetterName, string ArabicChar);

public sealed record GetAllLettersQuery : IRequest<List<LetterSummaryDto>>;

public sealed class GetAllLettersHandler : IRequestHandler<GetAllLettersQuery, List<LetterSummaryDto>>
{
    private readonly QuranAppDbContext _db;

    public GetAllLettersHandler(QuranAppDbContext db) => _db = db;

    public async Task<List<LetterSummaryDto>> Handle(
        GetAllLettersQuery request, CancellationToken cancellationToken)
    {
        return await _db.ArabicLetters
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .Select(l => new LetterSummaryDto(l.Id, l.LetterName, l.ArabicChar))
            .ToListAsync(cancellationToken);
    }
}
