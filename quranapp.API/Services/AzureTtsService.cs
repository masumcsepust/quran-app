using Microsoft.CognitiveServices.Speech;

namespace quranapp.API.Services;

public interface IAzureTtsService
{
    Task<byte[]> SynthesizeAsync(string text, CancellationToken ct = default);
}

public sealed class AzureTtsService : IAzureTtsService
{
    private readonly string _subscriptionKey;
    private readonly string _region;
    private readonly ILogger<AzureTtsService> _log;

    public AzureTtsService(IConfiguration cfg, ILogger<AzureTtsService> log)
    {
        _subscriptionKey = cfg["AzureSpeech:SubscriptionKey"]
            ?? throw new InvalidOperationException("AzureSpeech:SubscriptionKey is not configured.");
        _region = cfg["AzureSpeech:Region"]
            ?? throw new InvalidOperationException("AzureSpeech:Region is not configured.");
        _log = log;
    }

    public async Task<byte[]> SynthesizeAsync(string text, CancellationToken ct = default)
    {
        var config = SpeechConfig.FromSubscription(_subscriptionKey, _region);
        config.SpeechSynthesisVoiceName = "ar-SA-ZariyahNeural";
        config.SetSpeechSynthesisOutputFormat(
            SpeechSynthesisOutputFormat.Audio16Khz32KBitRateMonoMp3);

        // null audio config = in-memory output (no speaker device required)
        using var synthesizer = new SpeechSynthesizer(config, null);
        using var result      = await synthesizer.SpeakTextAsync(text);

        if (result.Reason == ResultReason.SynthesizingAudioCompleted)
        {
            _log.LogInformation("TTS synthesised {Chars} chars ({Bytes} bytes)",
                text.Length, result.AudioData.Length);
            return result.AudioData;
        }

        var detail = SpeechSynthesisCancellationDetails.FromResult(result);
        _log.LogError("TTS cancelled ({Reason}): {Details}", detail.Reason, detail.ErrorDetails);
        throw new InvalidOperationException(
            $"Azure TTS failed ({detail.Reason}): {detail.ErrorDetails}");
    }
}
