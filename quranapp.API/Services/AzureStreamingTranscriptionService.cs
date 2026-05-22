using System.Diagnostics;
using System.Text;
using System.Threading.Channels;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;

namespace quranapp.API.Services;

public interface IStreamingTranscriptionService
{
    /// <summary>
    /// Streams audio chunks to Azure continuous recognition, invoking
    /// <paramref name="onPartial"/> for each interim result and returning
    /// the final transcript when the stream ends.
    /// </summary>
    Task<string> TranscribeAsync(
        ChannelReader<byte[]> audioChunks,
        Action<string> onPartial,
        CancellationToken ct = default);

    /// <summary>
    /// Like <see cref="TranscribeAsync"/> but fires <paramref name="onSegment"/>
    /// for every committed (Recognized) segment instead of accumulating a return value.
    /// Used for continuous free-recitation where callers process segments individually.
    /// </summary>
    Task StreamAsync(
        ChannelReader<byte[]> audioChunks,
        Action<string> onPartial,
        Action<string> onSegment,
        CancellationToken ct = default);
}

public sealed class AzureStreamingTranscriptionService : IStreamingTranscriptionService
{
    private readonly string _subscriptionKey;
    private readonly string _region;
    private readonly ILogger<AzureStreamingTranscriptionService> _log;

    public AzureStreamingTranscriptionService(
        IConfiguration cfg,
        ILogger<AzureStreamingTranscriptionService> log)
    {
        _subscriptionKey = cfg["AzureSpeech:SubscriptionKey"]
            ?? throw new InvalidOperationException("AzureSpeech:SubscriptionKey is not configured.");
        _region = cfg["AzureSpeech:Region"]
            ?? throw new InvalidOperationException("AzureSpeech:Region is not configured.");
        _log = log;
    }

    public async Task<string> TranscribeAsync(
        ChannelReader<byte[]> audioChunks,
        Action<string> onPartial,
        CancellationToken ct = default)
    {
        // Azure expects 16 kHz mono 16-bit PCM
        var format = AudioStreamFormat.GetWaveFormatPCM(16000, 16, 1);
        using var pushStream = AudioInputStream.CreatePushStream(format);

        var speechConfig = SpeechConfig.FromSubscription(_subscriptionKey, _region);
        speechConfig.SpeechRecognitionLanguage = "ar-SA";

        using var audioConfig = AudioConfig.FromStreamInput(pushStream);
        using var recognizer  = new SpeechRecognizer(speechConfig, audioConfig);

        var finalText  = new StringBuilder();
        var sessionEnd = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        // Interim results → onPartial callback (called on SDK thread, must be sync)
        recognizer.Recognizing += (_, e) =>
        {
            if (e.Result.Reason == ResultReason.RecognizingSpeech &&
                !string.IsNullOrWhiteSpace(e.Result.Text))
                onPartial(e.Result.Text);
        };

        // Final segment committed by the recogniser
        recognizer.Recognized += (_, e) =>
        {
            if (e.Result.Reason == ResultReason.RecognizedSpeech)
                finalText.Append(e.Result.Text).Append(' ');
        };

        recognizer.SessionStopped += (_, _) =>
            sessionEnd.TrySetResult(finalText.ToString().Trim());

        recognizer.Canceled += (_, e) =>
        {
            if (e.Reason == CancellationReason.EndOfStream)
                sessionEnd.TrySetResult(finalText.ToString().Trim());
            else
                sessionEnd.TrySetException(new InvalidOperationException(
                    $"Azure Speech cancelled ({e.Reason}): {e.ErrorDetails}"));
        };

        await recognizer.StartContinuousRecognitionAsync();

        // ffmpeg: browser audio (WebM/Ogg/WAV) → 16 kHz mono s16le PCM → push stream
        await PipeAudioThroughFfmpegAsync(audioChunks, pushStream, ct);

        // Signal end-of-audio; Azure will emit remaining recognised segments then stop
        pushStream.Close();

        var result = await sessionEnd.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);
        await recognizer.StopContinuousRecognitionAsync();

        _log.LogInformation("Streaming transcription complete: {Text}", result);
        return result;
    }

    public async Task StreamAsync(
        ChannelReader<byte[]> audioChunks,
        Action<string> onPartial,
        Action<string> onSegment,
        CancellationToken ct = default)
    {
        var format = AudioStreamFormat.GetWaveFormatPCM(16000, 16, 1);
        using var pushStream = AudioInputStream.CreatePushStream(format);

        var speechConfig = SpeechConfig.FromSubscription(_subscriptionKey, _region);
        speechConfig.SpeechRecognitionLanguage = "ar-SA";

        using var audioConfig = AudioConfig.FromStreamInput(pushStream);
        using var recognizer  = new SpeechRecognizer(speechConfig, audioConfig);

        var sessionEnd = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        recognizer.Recognizing += (_, e) =>
        {
            if (e.Result.Reason == ResultReason.RecognizingSpeech &&
                !string.IsNullOrWhiteSpace(e.Result.Text))
                onPartial(e.Result.Text);
        };

        recognizer.Recognized += (_, e) =>
        {
            if (e.Result.Reason == ResultReason.RecognizedSpeech &&
                !string.IsNullOrWhiteSpace(e.Result.Text))
                onSegment(e.Result.Text);
        };

        recognizer.SessionStopped += (_, _) => sessionEnd.TrySetResult();

        recognizer.Canceled += (_, e) =>
        {
            if (e.Reason == CancellationReason.EndOfStream)
                sessionEnd.TrySetResult();
            else
                sessionEnd.TrySetException(new InvalidOperationException(
                    $"Azure Speech cancelled ({e.Reason}): {e.ErrorDetails}"));
        };

        await recognizer.StartContinuousRecognitionAsync();
        await PipeAudioThroughFfmpegAsync(audioChunks, pushStream, ct);
        pushStream.Close();

        await sessionEnd.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);
        await recognizer.StopContinuousRecognitionAsync();
    }

    // Converts browser audio (any format ffmpeg understands) to raw PCM via pipe
    private async Task PipeAudioThroughFfmpegAsync(
        ChannelReader<byte[]> audioChunks,
        PushAudioInputStream pushStream,
        CancellationToken ct)
    {
        var psi = new ProcessStartInfo("ffmpeg",
            "-y -i pipe:0 -f s16le -ar 16000 -ac 1 pipe:1")
        {
            RedirectStandardInput  = true,
            RedirectStandardOutput = true,
            RedirectStandardError  = true,
            UseShellExecute        = false,
            CreateNoWindow         = true,
        };

        using var proc = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start ffmpeg.");

        // Write incoming audio chunks → ffmpeg stdin
        var writeTask = Task.Run(async () =>
        {
            try
            {
                await foreach (var chunk in audioChunks.ReadAllAsync(ct))
                    await proc.StandardInput.BaseStream.WriteAsync(chunk, ct);
            }
            catch (OperationCanceledException) { }
            finally { proc.StandardInput.Close(); }
        }, CancellationToken.None);

        // Read PCM from ffmpeg stdout → Azure push stream
        var readTask = Task.Run(async () =>
        {
            var buf = new byte[4096];
            int n;
            while ((n = await proc.StandardOutput.BaseStream.ReadAsync(buf, CancellationToken.None)) > 0)
                pushStream.Write(buf, n);
        }, CancellationToken.None);

        await Task.WhenAll(writeTask, readTask);
        await proc.WaitForExitAsync(CancellationToken.None);

        if (proc.ExitCode != 0)
        {
            var err = await proc.StandardError.ReadToEndAsync(CancellationToken.None);
            _log.LogError("ffmpeg exited {Code}: {Err}", proc.ExitCode,
                err[..Math.Min(400, err.Length)]);
        }
    }
}
