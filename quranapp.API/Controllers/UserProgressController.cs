using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/progress")]
[Authorize]
public sealed class UserProgressController : ControllerBase
{
    private readonly IUserProgressService _userProgressService;
    private readonly ILearningProgressService _learningProgressService;

    public UserProgressController(
        IUserProgressService userProgressService,
        ILearningProgressService learningProgressService)
    {
        _userProgressService = userProgressService;
        _learningProgressService = learningProgressService;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ProgressSummaryResponse>> GetSummary(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var streak = await _userProgressService.GetSummaryAsync(userId, cancellationToken);
        var stats = await _learningProgressService.GetLearningStatsAsync(userId, cancellationToken);

        return Ok(new ProgressSummaryResponse(
            streak.CurrentStreakDays,
            stats.TotalXp,
            stats.CompletedLessonsCount,
            streak.IsActivityRecordedToday));
    }

    private bool TryGetUserId(out int userId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

public sealed record ProgressSummaryResponse(
    int CurrentStreakDays,
    int TotalXp,
    int CompletedLessonsCount,
    bool IsActivityRecordedToday);
