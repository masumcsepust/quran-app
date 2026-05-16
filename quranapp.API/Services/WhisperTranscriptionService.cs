using System.Diagnostics;

namespace quranapp.API.Services;

public interface ITranscriptionService
{
    Task<string> TranscribeAsync(byte[] audioBytes, CancellationToken ct = default);
}

public sealed class WhisperTranscriptionService : ITranscriptionService
{
    private readonly string _whisperBin;
    private readonly string _model;
    private readonly string _tempDir = Path.GetTempPath();
    private readonly ILogger<WhisperTranscriptionService> _log;

    public WhisperTranscriptionService(IConfiguration cfg, ILogger<WhisperTranscriptionService> log)
    {
        _whisperBin = cfg["Whisper:BinaryPath"] ?? "/home/mouse/whisper-env/bin/whisper";
        _model      = cfg["Whisper:Model"]      ?? "base";
        _log        = log;
    }

    public async Task<string> TranscribeAsync(byte[] audioBytes, CancellationToken ct = default)
    {
        var id      = Guid.NewGuid().ToString("N")[..8];
        var rawPath = Path.Combine(_tempDir, $"wsp_{id}.webm");
        var wavPath = Path.Combine(_tempDir, $"wsp_{id}.wav");
        var txtPath = Path.Combine(_tempDir, $"wsp_{id}.txt");

        try
        {
            // Write raw browser audio (WebM/Opus) to disk
            await File.WriteAllBytesAsync(rawPath, audioBytes, ct);

            // Convert to 16 kHz mono WAV — what Whisper expects
            await RunAsync("ffmpeg",
                $"-y -i \"{rawPath}\" -ar 16000 -ac 1 -sample_fmt s16 \"{wavPath}\"", ct);

            // Run Whisper CLI: outputs <wavPath_noext>.txt in the temp directory
            await RunAsync(_whisperBin,
                $"\"{wavPath}\" --language ar --model {_model} --output_format txt --output_dir \"{_tempDir}\" --fp16 False",
                ct);

            // Whisper writes the result as <stem>.txt  e.g. wsp_abc12345.txt
            var text = File.Exists(txtPath)
                ? (await File.ReadAllTextAsync(txtPath, ct)).Trim()
                : string.Empty;

            _log.LogInformation("Whisper transcription: {Text}", text);
            return text;
        }
        finally
        {
            TryDelete(rawPath);
            TryDelete(wavPath);
            TryDelete(txtPath);
        }
    }

    private async Task RunAsync(string exe, string args, CancellationToken ct)
    {
        var psi = new ProcessStartInfo(exe, args)
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
        };

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException($"Failed to start {exe}");

        var stderr = await proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);

        if (proc.ExitCode != 0)
        {
            _log.LogError("{Exe} exited {Code}: {Err}", Path.GetFileName(exe), proc.ExitCode, stderr);
            throw new InvalidOperationException(
                $"{Path.GetFileName(exe)} failed (exit {proc.ExitCode}): {stderr[..Math.Min(400, stderr.Length)]}");
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
