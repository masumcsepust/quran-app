namespace quranapp.API.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(string email, string username, string password, CancellationToken cancellationToken);

    Task<AuthResult> LoginAsync(string email, string password, CancellationToken cancellationToken);
}

public sealed record AuthResult(bool Success, string? Token = null, int? UserId = null, string? Username = null, string? Email = null, string? Role = null, string? Error = null);
