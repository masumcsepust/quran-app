using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Features.LipSync;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/lip-sync")]
[Authorize]
public sealed class LipSyncController : ControllerBase
{
    private readonly IRhubarbService     _rhubarb;
    private readonly QuranAppDbContext   _db;
    private readonly ILogger<LipSyncController> _log;

    private static readonly HashSet<string> AllowedExts =
        [".mp3", ".wav", ".ogg", ".flac", ".m4a"];

    public LipSyncController(
        IRhubarbService rhubarb,
        QuranAppDbContext db,
        ILogger<LipSyncController> log)
    {
        _rhubarb = rhubarb;
        _db      = db;
        _log     = log;
    }

    /// <summary>
    /// POST /api/v1/lip-sync/analyze
    /// Upload an audio file → run Rhubarb → return viseme timeline
    /// </summary>
    [HttpPost("analyze")]
    [RequestSizeLimit(20 * 1024 * 1024)] // 20 MB
    public async Task<ActionResult<AnalyzeResponse>> Analyze(
        IFormFile audio, CancellationToken ct)
    {
        if (audio is null || audio.Length == 0)
            return BadRequest(new { error = "No audio file provided." });

        var ext = Path.GetExtension(audio.FileName).ToLowerInvariant();
        if (!AllowedExts.Contains(ext))
            return BadRequest(new { error = $"Unsupported format '{ext}'. Use: mp3, wav, ogg, flac, m4a." });

        try
        {
            await using var stream = audio.OpenReadStream();
            var result = await _rhubarb.AnalyzeAsync(stream, audio.FileName, ct);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Rhubarb analysis failed for {File}", audio.FileName);
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/v1/lip-sync/save
    /// Save generated viseme timeline to an ArabicLetter record
    /// </summary>
    [HttpPost("save")]
    public async Task<ActionResult<SaveVisemesResponse>> Save(
        [FromBody] SaveVisemesRequest req, CancellationToken ct)
    {
        var letter = await _db.ArabicLetters.FindAsync([req.LetterId], ct);
        if (letter is null)
            return NotFound(new { error = $"Letter id={req.LetterId} not found." });

        letter.VisemeTimelineJson = JsonSerializer.Serialize(req.MouthCues,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await _db.SaveChangesAsync(ct);

        return Ok(new SaveVisemesResponse(true,
            $"Saved {req.MouthCues.Count} viseme frames for '{letter.LetterName}'."));
    }

    /// <summary>
    /// GET /api/v1/lip-sync/letters
    /// Returns all Arabic letters (for the studio letter picker)
    /// </summary>
    [HttpGet("letters")]
    public async Task<ActionResult<List<LetterPickerDto>>> GetLetters(CancellationToken ct)
    {
        var letters = await _db.ArabicLetters
            .OrderBy(l => l.Id)
            .Select(l => new LetterPickerDto(l.Id, l.LetterName, l.ArabicChar, l.AudioUrl))
            .ToListAsync(ct);

        return Ok(letters);
    }
}

public sealed record LetterPickerDto(
    int    Id,
    string LetterName,
    string ArabicChar,
    string AudioUrl);
