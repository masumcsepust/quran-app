using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Entities;
using quranapp.API.Repositories;

namespace quranapp.API.Controllers;

[ApiController]
[Route("api/v1/users")]
[Authorize(Roles = "Admin")]
public sealed class UserManagementController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UserManagementController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // GET /api/v1/users
    [HttpGet]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetAllAsync(cancellationToken);
        return Ok(users.Select(ToDto));
    }

    // GET /api/v1/users?role=Student
    [HttpGet("by-role")]
    public async Task<ActionResult<List<UserDto>>> GetByRole(
        [FromQuery] UserRole role,
        CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetByRoleAsync(role, cancellationToken);
        return Ok(users.Select(ToDto));
    }

    // GET /api/v1/users/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null) return NotFound();
        return Ok(ToDto(user));
    }

    // PUT /api/v1/users/{id}/role
    [HttpPut("{id:int}/role")]
    public async Task<IActionResult> UpdateRole(
        int id,
        [FromBody] UpdateRoleRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null) return NotFound();

        user.Role = request.Role;
        await _userRepository.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(user));
    }

    // PUT /api/v1/users/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null) return NotFound();

        user.Username = request.Username;
        user.Role = request.Role;
        await _userRepository.SaveChangesAsync(cancellationToken);
        return Ok(ToDto(user));
    }

    // DELETE /api/v1/users/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(id, cancellationToken);
        if (user is null) return NotFound();

        _userRepository.Delete(user);
        await _userRepository.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static UserDto ToDto(User u) =>
        new(u.Id, u.Username, u.Email, u.Role.ToString(), u.CreatedAt);
}

public sealed record UserDto(int Id, string Username, string Email, string Role, DateTime CreatedAt);

public sealed record UpdateRoleRequest([Required] UserRole Role);

public sealed record UpdateUserRequest(
    [Required][MinLength(3)][MaxLength(100)] string Username,
    [Required] UserRole Role);
