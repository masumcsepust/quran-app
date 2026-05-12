using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/profile")]
[Authorize]
public sealed class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    public async Task<ActionResult<ProfileResponse>> GetProfile(CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var profile = await _profileService.GetProfileAsync(userId, cancellationToken);

        if (profile is null) return NotFound(new { error = "User not found." });

        var badges = profile.Badges
            .Select(b => new BadgeResponse(b.Id, b.Icon, b.Label, b.Condition, b.Earned))
            .ToList();

        return Ok(new ProfileResponse(
            profile.Username,
            profile.Email,
            profile.UserLevel,
            profile.TotalXp,
            profile.CurrentStreak,
            profile.CompletedLessonsCount,
            badges));
    }

    private bool TryGetUserId(out int userId) =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}

public sealed record BadgeResponse(
    int Id,
    string Icon,
    string Label,
    string Condition,
    bool Earned);

public sealed record ProfileResponse(
    string Username,
    string Email,
    string UserLevel,
    int TotalXp,
    int CurrentStreak,
    int CompletedLessonsCount,
    List<BadgeResponse> Badges);
