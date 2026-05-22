using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/surahs/{surahId:int}/ayahs")]
[Authorize]
public sealed class AyahController : ControllerBase
{
    private readonly QuranAppDbContext _db;

    public AyahController(QuranAppDbContext db) => _db = db;

    // GET /api/v1/surahs/{surahId}/ayahs
    [HttpGet]
    public async Task<ActionResult<List<AyahDto>>> GetBySurah(int surahId, CancellationToken ct)
    {
        if (!await _db.Surahs.AnyAsync(s => s.Id == surahId, ct))
            return NotFound(new { error = $"Surah {surahId} not found." });

        var ayahs = await _db.Ayahs
            .AsNoTracking()
            .Where(a => a.SurahId == surahId)
            .OrderBy(a => a.Number)
            .ToListAsync(ct);

        return Ok(ayahs.Select(ToDto));
    }

    // GET /api/v1/surahs/{surahId}/ayahs/{ayahId}
    [HttpGet("{ayahId:int}")]
    public async Task<ActionResult<AyahDto>> GetById(int surahId, int ayahId, CancellationToken ct)
    {
        var ayah = await _db.Ayahs
            .FirstOrDefaultAsync(a => a.Id == ayahId && a.SurahId == surahId, ct);

        return ayah is null ? NotFound() : Ok(ToDto(ayah));
    }

    // POST /api/v1/surahs/{surahId}/ayahs
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AyahDto>> Create(
        int surahId,
        [FromBody] SaveAyahRequest req,
        CancellationToken ct)
    {
        if (!await _db.Surahs.AnyAsync(s => s.Id == surahId, ct))
            return NotFound(new { error = $"Surah {surahId} not found." });

        if (await _db.Ayahs.AnyAsync(a => a.SurahId == surahId && a.Number == req.Number, ct))
            return Conflict(new { error = $"Ayah number {req.Number} already exists in surah {surahId}." });

        var ayah = new Ayah
        {
            SurahId       = surahId,
            Number        = req.Number,
            ArabicText    = req.ArabicText,
            ArabicHtml    = req.ArabicHtml,
            Translation   = req.Translation,
            TranslationBn = req.TranslationBn
        };

        _db.Ayahs.Add(ayah);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { surahId, ayahId = ayah.Id }, ToDto(ayah));
    }

    // PUT /api/v1/surahs/{surahId}/ayahs/{ayahId}
    [HttpPut("{ayahId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AyahDto>> Update(
        int surahId,
        int ayahId,
        [FromBody] SaveAyahRequest req,
        CancellationToken ct)
    {
        var ayah = await _db.Ayahs
            .FirstOrDefaultAsync(a => a.Id == ayahId && a.SurahId == surahId, ct);

        if (ayah is null) return NotFound();

        if (await _db.Ayahs.AnyAsync(a => a.SurahId == surahId && a.Number == req.Number && a.Id != ayahId, ct))
            return Conflict(new { error = $"Ayah number {req.Number} already in use in surah {surahId}." });

        ayah.Number        = req.Number;
        ayah.ArabicText    = req.ArabicText;
        ayah.ArabicHtml    = req.ArabicHtml;
        ayah.Translation   = req.Translation;
        ayah.TranslationBn = req.TranslationBn;

        await _db.SaveChangesAsync(ct);
        return Ok(ToDto(ayah));
    }

    // DELETE /api/v1/surahs/{surahId}/ayahs/{ayahId}
    [HttpDelete("{ayahId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int surahId, int ayahId, CancellationToken ct)
    {
        var ayah = await _db.Ayahs
            .FirstOrDefaultAsync(a => a.Id == ayahId && a.SurahId == surahId, ct);

        if (ayah is null) return NotFound();

        _db.Ayahs.Remove(ayah);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static AyahDto ToDto(Ayah a) => new(
        a.Id, a.SurahId, a.Number,
        a.ArabicText, a.ArabicHtml,
        a.Translation, a.TranslationBn);
}

public sealed record AyahDto(
    int    Id,
    int    SurahId,
    int    Number,
    string ArabicText,
    string ArabicHtml,
    string Translation,
    string TranslationBn);

public sealed record SaveAyahRequest(
    [Required][Range(1, 286)]  int    Number,
    [Required]                 string ArabicText,
    [Required]                 string ArabicHtml,
                               string Translation,
                               string TranslationBn);
