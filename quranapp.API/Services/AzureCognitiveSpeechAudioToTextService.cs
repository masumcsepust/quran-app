using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.AudioToText;

namespace quranapp.API.Services;

/// <summary>
/// SK IAudioToTextService backed by Azure Cognitive Services Speech SDK (ar-SA).
/// Expects the AudioContent to already be a 16 kHz mono PCM WAV.
/// </summary>
public sealed class AzureCognitiveSpeechAudioToTextService : IAudioToTextService
{
    public IReadOnlyDictionary<string, object?> Attributes { get; } =
        new Dictionary<string, object?> { ["provider"] = "Azure Cognitive Services Speech" };

    private readonly string _subscriptionKey;
    private readonly string _region;
    private readonly ILogger<AzureCognitiveSpeechAudioToTextService> _log;

    public AzureCognitiveSpeechAudioToTextService(
        IConfiguration cfg,
        ILogger<AzureCognitiveSpeechAudioToTextService> log)
    {
        _subscriptionKey = cfg["AzureSpeech:SubscriptionKey"]
            ?? throw new InvalidOperationException("AzureSpeech:SubscriptionKey is not configured.");
        _region = cfg["AzureSpeech:Region"]
            ?? throw new InvalidOperationException("AzureSpeech:Region is not configured.");
        _log = log;
    }

    public async Task<IReadOnlyList<TextContent>> GetTextContentsAsync(
        AudioContent content,
        PromptExecutionSettings? executionSettings = null,
        Kernel? kernel = null,
        CancellationToken cancellationToken = default)
    {
        var wavBytes = content.Data?.ToArray()
            ?? throw new InvalidOperationException("AudioContent contains no audio data.");

        var wavPath = Path.Combine(Path.GetTempPath(), $"sk_az_{Guid.NewGuid():N}.wav");
        try
        {
            await File.WriteAllBytesAsync(wavPath, wavBytes, cancellationToken);

            var speechConfig = SpeechConfig.FromSubscription(_subscriptionKey, _region);
            speechConfig.SpeechRecognitionLanguage = "ar-SA";

            using var audioConfig = AudioConfig.FromWavFileInput(wavPath);
            using var recognizer  = new SpeechRecognizer(speechConfig, audioConfig);

            var result = await recognizer.RecognizeOnceAsync();

            switch (result.Reason)
            {
                case ResultReason.RecognizedSpeech:
                    _log.LogInformation("Azure Speech recognised: {Text}", result.Text);
                    return [new TextContent(result.Text)];

                case ResultReason.NoMatch:
                    _log.LogWarning("Azure Speech: no speech recognised (NoMatch).");
                    return [new TextContent(string.Empty)];

                default:
                    var detail = CancellationDetails.FromResult(result);
                    _log.LogError("Azure Speech cancelled: {Reason} — {Msg}", detail.Reason, detail.ErrorDetails);
                    throw new InvalidOperationException(
                        $"Azure Speech recognition failed ({detail.Reason}): {detail.ErrorDetails}");
            }
        }
        finally
        {
            try { if (File.Exists(wavPath)) File.Delete(wavPath); } catch { }
        }
    }
}
