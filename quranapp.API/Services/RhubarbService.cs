using System.Diagnostics;
using System.Text.Json;
using quranapp.API.Features.LipSync;

namespace quranapp.API.Services;

public interface IRhubarbService
{
    Task<AnalyzeResponse> AnalyzeAsync(Stream audioStream, string fileName, CancellationToken ct);
}

public sealed class RhubarbService : IRhubarbService
{
    private readonly string _binaryPath;
    private readonly string _tempDir;
    private readonly ILogger<RhubarbService> _log;

    // Maps Rhubarb mouth shape codes → our 5 viseme keys
    private static readonly Dictionary<string, string> ShapeMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["X"] = "idle",
        ["A"] = "idle",
        ["B"] = "open",
        ["C"] = "open",
        ["D"] = "wide_aa",
        ["E"] = "round",
        ["F"] = "round",
        ["G"] = "open",
        ["H"] = "bite",
    };

    private readonly string _workingDir;

    public RhubarbService(IConfiguration cfg, ILogger<RhubarbService> log)
    {
        var rawPath = cfg["Rhubarb:BinaryPath"]
            ?? throw new InvalidOperationException("Rhubarb:BinaryPath not configured");

        // Resolve relative path from the content root (where the app runs)
        _binaryPath  = Path.IsPathRooted(rawPath)
            ? rawPath
            : Path.GetFullPath(rawPath);

        // Rhubarb must run from its own folder so it can find res/sphinx/acoustic-model
        _workingDir = Path.GetDirectoryName(_binaryPath)!;
        _tempDir    = Path.GetTempPath();
        _log        = log;
    }

    public async Task<AnalyzeResponse> AnalyzeAsync(
        Stream audioStream, string fileName, CancellationToken ct)
    {
        var id       = Guid.NewGuid().ToString("N")[..8];
        var ext      = Path.GetExtension(fileName).ToLowerInvariant();
        var audioPath = Path.Combine(_tempDir, $"rhubarb_{id}{ext}");
        var outPath   = Path.Combine(_tempDir, $"rhubarb_{id}.json");

        try
        {
            // Write uploaded audio to temp file
            await using (var fs = File.Create(audioPath))
                await audioStream.CopyToAsync(fs, ct);

            // Convert non-WAV to WAV via ffmpeg (Rhubarb requires WAV or OGG)
            var inputPath = audioPath;
            if (ext is not ".wav" and not ".ogg")
            {
                var wavPath = Path.Combine(_tempDir, $"rhubarb_{id}.wav");
                await RunProcessAsync("ffmpeg",
                    $"-y -i \"{audioPath}\" -ar 16000 -ac 1 \"{wavPath}\"", ct);
                inputPath = wavPath;
            }

            // Run Rhubarb
            await RunProcessAsync(_binaryPath,
                $"-r phonetic -f json -q -o \"{outPath}\" \"{inputPath}\"", ct);

            // Parse output
            var json   = await File.ReadAllTextAsync(outPath, ct);
            var output = JsonSerializer.Deserialize<RhubarbOutput>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("Rhubarb returned empty output");

            // Map Rhubarb codes → our viseme keys
            var frames = output.MouthCues.Select(c => new VisemeFrame(
                c.Start,
                c.End,
                ShapeMap.GetValueOrDefault(c.Value, "idle")
            )).ToList();

            return new AnalyzeResponse(output.Metadata.Duration, frames.Count, frames);
        }
        finally
        {
            TryDelete(audioPath);
            TryDelete(outPath);
            var wavClean = Path.Combine(_tempDir, $"rhubarb_{id}.wav");
            TryDelete(wavClean);
        }
    }

    private async Task RunProcessAsync(string exe, string args, CancellationToken ct)
    {
        // Use the rhubarb folder as working directory so it finds res/sphinx/acoustic-model
        var workDir = string.Equals(exe, _binaryPath, StringComparison.Ordinal)
            ? _workingDir
            : null;

        var psi = new ProcessStartInfo(exe, args)
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
            WorkingDirectory       = workDir ?? string.Empty,
        };

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException($"Failed to start {exe}");

        var stderr = await proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);

        if (proc.ExitCode != 0)
        {
            _log.LogError("{Exe} exited {Code}: {Err}", exe, proc.ExitCode, stderr);
            throw new InvalidOperationException(
                $"{Path.GetFileName(exe)} failed (exit {proc.ExitCode}): {stderr[..Math.Min(300, stderr.Length)]}");
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { /* ignore */ }
    }
}
