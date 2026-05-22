using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/quran")]
//[Authorize]
public sealed class QuranController : ControllerBase
{
    private readonly IQuranService _quranService;

    public QuranController(IQuranService quranService)
    {
        _quranService = quranService;
    }

    [HttpGet("surahs")]
    public async Task<ActionResult<List<SurahListResponse>>> GetSurahs([FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
    {
        string language = acceptLanguage?.StartsWith("bn") == true ? "bn" : (acceptLanguage?.StartsWith("ar") == true ? "ar" : "en");
        var surahs = await _quranService.GetSurahsAsync(language, cancellationToken);

        return Ok(surahs.Select(s => new SurahListResponse(
            s.Id, s.Number, s.ArabicName, s.NameTransliterated,
            s.NameTranslation, s.TotalAyahs, s.RevealationType, s.JuzNumber)));
    }

    [HttpGet("surahs/{id:int}/ayahs")]
    public async Task<ActionResult<SurahDetailResponse>> GetSurahAyahs(
        int id, [FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
    {
        string language = acceptLanguage?.StartsWith("bn") == true ? "bn" : (acceptLanguage?.StartsWith("ar") == true ? "ar" : "en");
        var surah = await _quranService.GetSurahWithAyahsAsync(id, language, cancellationToken);

        if (surah is null)
            return NotFound(new { error = $"Surah {id} not found." });

        var ayahs = surah.Ayahs.Select(a => new AyahResponse(
            a.Number, a.ArabicText, a.ArabicHtml, a.Translation)).ToList();

        return Ok(new SurahDetailResponse(
            surah.SurahId, surah.Number, surah.ArabicName, surah.NameTransliterated,
            surah.NameTranslation, surah.TotalAyahs, surah.RevealationType, surah.JuzNumber, ayahs));
    }
}

public sealed record SurahListResponse(
    int Id,
    int Number,
    string ArabicName,
    string NameTransliterated,
    string NameTranslation,
    int TotalAyahs,
    string RevealationType,
    int JuzNumber);

public sealed record AyahResponse(
    int Number,
    string ArabicText,
    string ArabicHtml,
    string Translation);

public sealed record SurahDetailResponse(
    int SurahId,
    int Number,
    string ArabicName,
    string NameTransliterated,
    string NameTranslation,
    int TotalAyahs,
    string RevealationType,
    int JuzNumber,
    List<AyahResponse> Ayahs);
