using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Entities;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/arabic-letters")]
[Authorize]
public sealed class ArabicLetterController : ControllerBase
{
    private readonly QuranAppDbContext _db;

    public ArabicLetterController(QuranAppDbContext db) => _db = db;

    // GET /api/v1/arabic-letters
    [HttpGet]
    public async Task<ActionResult<List<ArabicLetterDto>>> GetAll(CancellationToken ct)
    {
        var letters = await _db.ArabicLetters
            .AsNoTracking()
            .OrderBy(l => l.Id)
            .ToListAsync(ct);

        return Ok(letters.Select(ToDto));
    }

    // GET /api/v1/arabic-letters/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArabicLetterDto>> GetById(int id, CancellationToken ct)
    {
        var letter = await _db.ArabicLetters.FindAsync([id], ct);
        return letter is null ? NotFound() : Ok(ToDto(letter));
    }

    // POST /api/v1/arabic-letters
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ArabicLetterDto>> Create(
        [FromBody] SaveArabicLetterRequest req,
        CancellationToken ct)
    {
        if (!IsValidJson(req.VisemeTimelineJson))
            return BadRequest(new { error = "visemeTimelineJson must be valid JSON." });

        var letter = new ArabicLetter
        {
            LetterName         = req.LetterName,
            ArabicChar         = req.ArabicChar,
            AudioUrl           = req.AudioUrl,
            VisemeTimelineJson = req.VisemeTimelineJson
        };

        _db.ArabicLetters.Add(letter);
        await _db.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = letter.Id }, ToDto(letter));
    }

    // PUT /api/v1/arabic-letters/{id}
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ArabicLetterDto>> Update(
        int id,
        [FromBody] SaveArabicLetterRequest req,
        CancellationToken ct)
    {
        if (!IsValidJson(req.VisemeTimelineJson))
            return BadRequest(new { error = "visemeTimelineJson must be valid JSON." });

        var letter = await _db.ArabicLetters.FindAsync([id], ct);
        if (letter is null) return NotFound();

        letter.LetterName         = req.LetterName;
        letter.ArabicChar         = req.ArabicChar;
        letter.AudioUrl           = req.AudioUrl;
        letter.VisemeTimelineJson = req.VisemeTimelineJson;

        await _db.SaveChangesAsync(ct);
        return Ok(ToDto(letter));
    }

    // DELETE /api/v1/arabic-letters/{id}
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var letter = await _db.ArabicLetters.FindAsync([id], ct);
        if (letter is null) return NotFound();

        _db.ArabicLetters.Remove(letter);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static ArabicLetterDto ToDto(ArabicLetter l) =>
        new(l.Id, l.LetterName, l.ArabicChar, l.AudioUrl, l.VisemeTimelineJson);

    private static bool IsValidJson(string json)
    {
        try { JsonDocument.Parse(json); return true; }
        catch { return false; }
    }
}

public sealed record ArabicLetterDto(
    int    Id,
    string LetterName,
    string ArabicChar,
    string AudioUrl,
    string VisemeTimelineJson);

public sealed record SaveArabicLetterRequest(
    [Required][MaxLength(100)] string LetterName,
    [Required][MaxLength(10)]  string ArabicChar,
    [Required][MaxLength(500)] string AudioUrl,
    [Required]                 string VisemeTimelineJson);
