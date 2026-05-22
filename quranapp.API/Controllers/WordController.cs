using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/ayahs/{ayahId:int}/words")]
[Authorize]
public sealed class WordController : ControllerBase
{
    private readonly QuranAppDbContext _db;

    public WordController(QuranAppDbContext db) => _db = db;

    // GET /api/v1/ayahs/{ayahId}/words
    [HttpGet]
    public async Task<ActionResult<List<WordDto>>> GetByAyah(int ayahId, CancellationToken ct)
    {
        if (!await _db.Ayahs.AnyAsync(a => a.Id == ayahId, ct))
            return NotFound(new { error = $"Ayah {ayahId} not found." });

        var words = await _db.Words
            .AsNoTracking()
            .Where(w => w.VerseId == ayahId)
            .OrderBy(w => w.WordOrdered)
            .ToListAsync(ct);

        return Ok(words.Select(ToDto));
    }

    // GET /api/v1/ayahs/{ayahId}/words/{wordId}
    [HttpGet("{wordId:int}")]
    public async Task<ActionResult<WordDto>> GetById(int ayahId, int wordId, CancellationToken ct)
    {
        var word = await _db.Words
            .FirstOrDefaultAsync(w => w.Id == wordId && w.VerseId == ayahId, ct);

        return word is null ? NotFound() : Ok(ToDto(word));
    }

    // POST /api/v1/ayahs/{ayahId}/words
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<WordDto>> Create(
        int ayahId,
        [FromBody] SaveWordRequest req,
        CancellationToken ct)
    {
        if (!await _db.Ayahs.AnyAsync(a => a.Id == ayahId, ct))
            return NotFound(new { error = $"Ayah {ayahId} not found." });

        if (await _db.Words.AnyAsync(w => w.VerseId == ayahId && w.WordOrdered == req.WordOrdered, ct))
            return Conflict(new { error = $"Word order {req.WordOrdered} already exists in ayah {ayahId}." });

        var word = new Word
        {
            VerseId     = ayahId,
            WordOrdered = req.WordOrdered,
            TextAr      = req.TextAr,
            TextBn      = req.TextBn,
            TextEn      = req.TextEn
        };

        _db.Words.Add(word);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { ayahId, wordId = word.Id }, ToDto(word));
    }

    // PUT /api/v1/ayahs/{ayahId}/words/{wordId}
    [HttpPut("{wordId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<WordDto>> Update(
        int ayahId,
        int wordId,
        [FromBody] SaveWordRequest req,
        CancellationToken ct)
    {
        var word = await _db.Words
            .FirstOrDefaultAsync(w => w.Id == wordId && w.VerseId == ayahId, ct);

        if (word is null) return NotFound();

        if (await _db.Words.AnyAsync(w => w.VerseId == ayahId && w.WordOrdered == req.WordOrdered && w.Id != wordId, ct))
            return Conflict(new { error = $"Word order {req.WordOrdered} already in use in ayah {ayahId}." });

        word.WordOrdered = req.WordOrdered;
        word.TextAr      = req.TextAr;
        word.TextBn      = req.TextBn;
        word.TextEn      = req.TextEn;

        await _db.SaveChangesAsync(ct);
        return Ok(ToDto(word));
    }

    // DELETE /api/v1/ayahs/{ayahId}/words/{wordId}
    [HttpDelete("{wordId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int ayahId, int wordId, CancellationToken ct)
    {
        var word = await _db.Words
            .FirstOrDefaultAsync(w => w.Id == wordId && w.VerseId == ayahId, ct);

        if (word is null) return NotFound();

        _db.Words.Remove(word);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/v1/ayahs/{ayahId}/words/bulk-upload
    // Excel columns (row 1 = header): word_ordered | text_ar | text_bn | text_en
    [HttpPost("bulk-upload")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<BulkUploadResult>> BulkUpload(
        int ayahId,
        IFormFile file,
        CancellationToken ct)
    {
        if (!await _db.Ayahs.AnyAsync(a => a.Id == ayahId, ct))
            return NotFound(new { error = $"Ayah {ayahId} not found." });

        if (file is null || file.Length == 0)
            return BadRequest(new { error = "No file uploaded." });

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".xlsx" or ".xls"))
            return BadRequest(new { error = "Only .xlsx / .xls files are supported." });

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        List<Word> toInsert = [];
        List<string> errors = [];

        using var stream = file.OpenReadStream();
        using var package = new ExcelPackage(stream);

        var sheet = package.Workbook.Worksheets[0];
        if (sheet is null)
            return BadRequest(new { error = "Workbook has no worksheets." });

        int lastRow = sheet.Dimension?.End.Row ?? 0;

        for (int row = 2; row <= lastRow; row++)
        {
            var orderedRaw = sheet.Cells[row, 1].Text.Trim();
            var textAr     = sheet.Cells[row, 2].Text.Trim();
            var textBn     = sheet.Cells[row, 3].Text.Trim();
            var textEn     = sheet.Cells[row, 4].Text.Trim();

            if (string.IsNullOrEmpty(orderedRaw) && string.IsNullOrEmpty(textAr))
                continue; // skip blank rows

            if (!int.TryParse(orderedRaw, out int ordered) || ordered < 1)
            {
                errors.Add($"Row {row}: invalid word_ordered value '{orderedRaw}'.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(textAr))
            {
                errors.Add($"Row {row}: text_ar is required.");
                continue;
            }

            if (toInsert.Any(w => w.WordOrdered == ordered))
            {
                errors.Add($"Row {row}: duplicate word_ordered {ordered} within the uploaded file.");
                continue;
            }

            toInsert.Add(new Word
            {
                VerseId     = ayahId,
                WordOrdered = ordered,
                TextAr      = textAr,
                TextBn      = textBn,
                TextEn      = textEn
            });
        }

        if (errors.Count > 0)
            return UnprocessableEntity(new { errors });

        // Upsert: update existing, insert new
        var incomingOrders = toInsert.Select(w => w.WordOrdered).ToList();
        var existing = await _db.Words
            .Where(w => w.VerseId == ayahId && incomingOrders.Contains(w.WordOrdered))
            .ToListAsync(ct);

        var existingMap = existing.ToDictionary(w => w.WordOrdered);
        int inserted = 0, updated = 0;

        foreach (var w in toInsert)
        {
            if (existingMap.TryGetValue(w.WordOrdered, out var dbWord))
            {
                dbWord.TextAr = w.TextAr;
                dbWord.TextBn = w.TextBn;
                dbWord.TextEn = w.TextEn;
                updated++;
            }
            else
            {
                _db.Words.Add(w);
                inserted++;
            }
        }

        await _db.SaveChangesAsync(ct);
        return Ok(new BulkUploadResult(inserted, updated, 0));
    }

    private static WordDto ToDto(Word w) =>
        new(w.Id, w.VerseId, w.WordOrdered, w.TextAr, w.TextBn, w.TextEn);
}

public sealed record WordDto(
    int    Id,
    int    VerseId,
    int    WordOrdered,
    string TextAr,
    string TextBn,
    string TextEn);

public sealed record SaveWordRequest(
    [Required][Range(1, 10000)] int    WordOrdered,
    [Required]                  string TextAr,
                                string TextBn = "",
                                string TextEn = "");

public sealed record BulkUploadResult(int Inserted, int Updated, int Skipped);
