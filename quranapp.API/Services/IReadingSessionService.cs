using System.Text.Json;
using StackExchange.Redis;

namespace quranapp.API.Services;

public record AyahWordResult(string Word, bool Matched, double Score);

public record AyahReadingResult(
    int AyahNumber,
    double OverallScore,
    bool Skipped,
    List<AyahWordResult> Words);

public record ReadingSessionState(
    string SessionId,
    int SurahId,
    int TotalAyahs,
    int CurrentAyahIndex,
    List<AyahReadingResult> Results,
    DateTime StartedAt);

public interface IReadingSessionService
{
    Task<string> CreateAsync(int surahId, int totalAyahs, int startAyahIndex = 0);
    Task<ReadingSessionState?> GetAsync(string sessionId);
    Task RecordResultAsync(string sessionId, AyahReadingResult result);
    Task DeleteAsync(string sessionId);
}

public sealed class ReadingSessionService : IReadingSessionService
{
    private static readonly TimeSpan SessionTtl = TimeSpan.FromHours(24);
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private readonly IDatabase _db;

    public ReadingSessionService(IConnectionMultiplexer redis) => _db = redis.GetDatabase();

    public async Task<string> CreateAsync(int surahId, int totalAyahs, int startAyahIndex = 0)
    {
        var sessionId = Guid.NewGuid().ToString("N");
        var state = new ReadingSessionState(sessionId, surahId, totalAyahs, startAyahIndex, [], DateTime.UtcNow);
        await _db.StringSetAsync(Key(sessionId), JsonSerializer.Serialize(state, JsonOpts), SessionTtl);
        return sessionId;
    }

    public async Task<ReadingSessionState?> GetAsync(string sessionId)
    {
        var val = await _db.StringGetAsync(Key(sessionId));
        return val.HasValue ? JsonSerializer.Deserialize<ReadingSessionState>((string)val!, JsonOpts) : null;
    }

    public async Task RecordResultAsync(string sessionId, AyahReadingResult result)
    {
        var state = await GetAsync(sessionId);
        if (state is null) return;
        var updated = state with { Results = [.. state.Results, result] };
        await _db.StringSetAsync(Key(sessionId), JsonSerializer.Serialize(updated, JsonOpts), SessionTtl);
    }

    public Task DeleteAsync(string sessionId) => _db.KeyDeleteAsync(Key(sessionId));

    private static string Key(string id) => $"reading:session:{id}";
}
