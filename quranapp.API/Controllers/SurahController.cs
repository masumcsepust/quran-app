using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/surahs")]
[Authorize]
public sealed class SurahController : ControllerBase
{
    private readonly QuranAppDbContext _db;

    public SurahController(QuranAppDbContext db) => _db = db;

    // GET /api/v1/surahs
    [HttpGet]
    public async Task<ActionResult<List<SurahDto>>> GetAll(CancellationToken ct)
    {
        var surahs = await _db.Surahs
            .AsNoTracking()
            .OrderBy(s => s.Number)
            .ToListAsync(ct);

        return Ok(surahs.Select(ToDto));
    }

    // GET /api/v1/surahs/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<SurahDto>> GetById(int id, CancellationToken ct)
    {
        var surah = await _db.Surahs.FindAsync([id], ct);
        return surah is null ? NotFound() : Ok(ToDto(surah));
    }

    // POST /api/v1/surahs
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SurahDto>> Create(
        [FromBody] SaveSurahRequest req,
        CancellationToken ct)
    {
        if (await _db.Surahs.AnyAsync(s => s.Number == req.Number, ct))
            return Conflict(new { error = $"Surah number {req.Number} already exists." });

        var surah = new Surah
        {
            Number              = req.Number,
            ArabicName          = req.ArabicName,
            NameTransliterated  = req.NameTransliterated,
            NameTranslation     = req.NameTranslation,
            NameTranslationBn   = req.NameTranslationBn,
            TotalAyahs          = req.TotalAyahs,
            RevealationType     = req.RevealationType,
            JuzNumber           = req.JuzNumber
        };

        _db.Surahs.Add(surah);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = surah.Id }, ToDto(surah));
    }

    // PUT /api/v1/surahs/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SurahDto>> Update(
        int id,
        [FromBody] SaveSurahRequest req,
        CancellationToken ct)
    {
        var surah = await _db.Surahs.FindAsync([id], ct);
        if (surah is null) return NotFound();

        if (await _db.Surahs.AnyAsync(s => s.Number == req.Number && s.Id != id, ct))
            return Conflict(new { error = $"Surah number {req.Number} already in use." });

        surah.Number             = req.Number;
        surah.ArabicName         = req.ArabicName;
        surah.NameTransliterated = req.NameTransliterated;
        surah.NameTranslation    = req.NameTranslation;
        surah.NameTranslationBn  = req.NameTranslationBn;
        surah.TotalAyahs         = req.TotalAyahs;
        surah.RevealationType    = req.RevealationType;
        surah.JuzNumber          = req.JuzNumber;

        await _db.SaveChangesAsync(ct);
        return Ok(ToDto(surah));
    }

    // DELETE /api/v1/surahs/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var surah = await _db.Surahs.FindAsync([id], ct);
        if (surah is null) return NotFound();

        _db.Surahs.Remove(surah);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // POST /api/v1/surahs/{id}/process-words
    // Splits each ayah's Arabic, English, and Bengali text by whitespace and upserts into the word table.
    [HttpPost("{id:int}/process-words")]
    //[Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProcessWordsResult>> ProcessWords(int id, CancellationToken ct)
    {
        var ayahs = await _db.Ayahs
            .Where(a => a.SurahId == id)
            .OrderBy(a => a.Number)
            .ToListAsync(ct);

        if (ayahs.Count == 0)
            return NotFound(new { error = $"Surah {id} not found or has no ayahs." });

        var ayahIds = ayahs.Select(a => a.Id).ToList();

        var existingWords = await _db.Words
            .Where(w => ayahIds.Contains(w.VerseId))
            .ToListAsync(ct);

        var existingMap = existingWords.ToDictionary(w => (w.VerseId, w.WordOrdered));

        int inserted = 0, updated = 0;

        foreach (var ayah in ayahs)
        {
            var arTokens = Split(ayah.ArabicText);
            var enTokens = Split(ayah.Translation);
            var bnTokens = Split(ayah.TranslationBn);

            for (int i = 0; i < arTokens.Length; i++)
            {
                int order  = i + 1;
                string ar  = arTokens[i];
                string en  = i < enTokens.Length ? enTokens[i] : string.Empty;
                string bn  = i < bnTokens.Length ? bnTokens[i] : string.Empty;

                if (existingMap.TryGetValue((ayah.Id, order), out var existing))
                {
                    if (existing.TextAr != ar || existing.TextEn != en || existing.TextBn != bn)
                    {
                        existing.TextAr = ar;
                        existing.TextEn = en;
                        existing.TextBn = bn;
                        updated++;
                    }
                }
                else
                {
                    _db.Words.Add(new Word { VerseId = ayah.Id, WordOrdered = order, TextAr = ar, TextEn = en, TextBn = bn });
                    inserted++;
                }
            }
        }

        await _db.SaveChangesAsync(ct);
        return Ok(new ProcessWordsResult(ayahs.Count, inserted, updated));
    }

    private static string[] Split(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static SurahDto ToDto(Surah s) => new(
        s.Id, s.Number, s.ArabicName, s.NameTransliterated,
        s.NameTranslation, s.NameTranslationBn,
        s.TotalAyahs, s.RevealationType, s.JuzNumber);
}

public sealed record SurahDto(
    int    Id,
    int    Number,
    string ArabicName,
    string NameTransliterated,
    string NameTranslation,
    string NameTranslationBn,
    int    TotalAyahs,
    string RevealationType,
    int    JuzNumber);

public sealed record ProcessWordsResult(int AyahsProcessed, int Inserted, int Updated);

public sealed record SaveSurahRequest(
    [Required][Range(1, 114)]      int    Number,
    [Required][MaxLength(100)]     string ArabicName,
    [Required][MaxLength(100)]     string NameTransliterated,
    [Required][MaxLength(200)]     string NameTranslation,
                                   string NameTranslationBn,
    [Required][Range(1, 286)]      int    TotalAyahs,
    [Required][MaxLength(10)]      string RevealationType,
    [Required][Range(1, 30)]       int    JuzNumber);
