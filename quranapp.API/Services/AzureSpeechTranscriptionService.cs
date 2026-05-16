using System.Diagnostics;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.AudioToText;

namespace quranapp.API.Services;

public sealed class AzureSpeechTranscriptionService : ITranscriptionService
{
    private readonly IAudioToTextService _audioToText;
    private readonly string _tempDir = Path.GetTempPath();
    private readonly ILogger<AzureSpeechTranscriptionService> _log;

    public AzureSpeechTranscriptionService(
        IAudioToTextService audioToText,
        ILogger<AzureSpeechTranscriptionService> log)
    {
        _audioToText = audioToText;
        _log = log;
    }

    public async Task<string> TranscribeAsync(byte[] audioBytes, CancellationToken ct = default)
    {
        var id      = Guid.NewGuid().ToString("N")[..8];
        var rawPath = Path.Combine(_tempDir, $"az_{id}.raw");
        var wavPath = Path.Combine(_tempDir, $"az_{id}.wav");

        try
        {
            // 1. Persist raw browser audio (WebM/Opus or WAV)
            await File.WriteAllBytesAsync(rawPath, audioBytes, ct);

            // 2. Normalise to 16 kHz mono PCM WAV — required by Azure Speech SDK
            await RunFfmpegAsync(rawPath, wavPath, ct);

            // 3. Wrap as SK AudioContent and dispatch through the kernel service
            var wavBytes     = await File.ReadAllBytesAsync(wavPath, ct);
            var audioContent = new AudioContent(BinaryData.FromBytes(wavBytes), mimeType: "audio/wav");

            var results = await _audioToText.GetTextContentsAsync(audioContent, cancellationToken: ct);
            var text    = results.FirstOrDefault()?.Text ?? string.Empty;

            _log.LogInformation("Transcription result: {Text}", text);
            return text;
        }
        finally
        {
            TryDelete(rawPath);
            TryDelete(wavPath);
        }
    }

    private async Task RunFfmpegAsync(string input, string output, CancellationToken ct)
    {
        var psi = new ProcessStartInfo("ffmpeg",
            $"-y -i \"{input}\" -ar 16000 -ac 1 -sample_fmt s16 \"{output}\"")
        {
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
        };

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start ffmpeg.");

        var stderr = await proc.StandardError.ReadToEndAsync(ct);
        await proc.WaitForExitAsync(ct);

        if (proc.ExitCode != 0)
        {
            _log.LogError("ffmpeg exited {Code}: {Err}", proc.ExitCode, stderr);
            throw new InvalidOperationException(
                $"ffmpeg failed (exit {proc.ExitCode}): {stderr[..Math.Min(400, stderr.Length)]}");
        }
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
