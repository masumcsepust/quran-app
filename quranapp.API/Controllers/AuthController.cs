using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.RegisterAsync(
            request.Email, request.Username, request.Password, cancellationToken);

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Ok(new AuthResponse(result.Token!, result.UserId!.Value, result.Username!, result.Email!, result.Role!));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(
            request.Email, request.Password, cancellationToken);

        if (!result.Success)
            return Unauthorized(new { error = result.Error });

        return Ok(new AuthResponse(result.Token!, result.UserId!.Value, result.Username!, result.Email!, result.Role!));
    }
}

public sealed record RegisterRequest(
    [Required][EmailAddress] string Email,
    [Required][MinLength(3)][MaxLength(100)] string Username,
    [Required][MinLength(6)] string Password);

public sealed record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password);

public sealed record AuthResponse(string Token, int UserId, string Username, string Email, string Role);
