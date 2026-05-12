using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/learning")]
[Authorize]
public sealed class LearningController : ControllerBase
{
    private readonly ILearningProgressService _learningProgressService;

    public LearningController(ILearningProgressService learningProgressService)
    {
        _learningProgressService = learningProgressService;
    }

    [HttpGet("lessons")]
    public async Task<ActionResult<List<LessonItemResponse>>> GetLessons([FromHeader(Name = "Accept-Language")] string? acceptLanguage, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        string language = acceptLanguage?.StartsWith("bn") == true ? "bn" : (acceptLanguage?.StartsWith("ar") == true ? "ar" : "en");
        var lessons = await _learningProgressService.GetLessonsAsync(userId, language, cancellationToken);

        return Ok(lessons.Select(l => new LessonItemResponse(
            l.Id, l.Title, l.ArabicText, l.Description, l.RewardXp, l.IsPremium, l.IsCompleted)));
    }

    [HttpPost("complete-lesson")]
    public async Task<ActionResult<CompleteLessonResponse>> CompleteLesson(
        [FromBody] CompleteLessonRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        try
        {
            var result = await _learningProgressService.CompleteLessonAsync(
                userId, request.ContentId, cancellationToken);

            return Ok(new CompleteLessonResponse(
                result.XpEarned,
                result.TotalXp,
                result.CompletedLessonsCount,
                result.CurrentStreakDays));
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    private bool TryGetUserId(out int userId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

public sealed record CompleteLessonRequest(int ContentId);

public sealed record CompleteLessonResponse(
    int XpEarned,
    int TotalXp,
    int CompletedLessonsCount,
    int CurrentStreakDays);

public sealed record LessonItemResponse(
    int Id,
    string Title,
    string ArabicText,
    string Description,
    int RewardXp,
    bool IsPremium,
    bool IsCompleted);
