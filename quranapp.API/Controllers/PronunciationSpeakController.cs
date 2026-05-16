using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[Route("api/pronunciation")]
[ApiController]
public class PronunciationSpeakController : ControllerBase
{
    [HttpGet("speak")]
    public async Task<IActionResult> Speak(
        [FromQuery] string? text,
        [FromServices] IAzureTtsService tts,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest("Query parameter 'text' is required.");

        var audio = await tts.SynthesizeAsync(text.Trim(), ct);
        return File(audio, "audio/mpeg");
    }
}
