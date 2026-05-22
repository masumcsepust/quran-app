using System.Diagnostics;
using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.CognitiveServices.Speech.PronunciationAssessment;

namespace quranapp.API.Services;

public record PhonemeScore(string Phoneme, double AccuracyScore);
public record WordAssessment(string Word, double AccuracyScore, IReadOnlyList<PhonemeScore> Phonemes);
public record LetterAssessmentResult(
    string RecognizedText,
    double AccuracyScore,
    double FluencyScore,
    double CompletenessScore,
    double PronunciationScore,
    bool   IsAccepted,
    IReadOnlyList<WordAssessment> Words);

public interface IAzurePronunciationAssessmentService
{
    Task<LetterAssessmentResult> AssessAsync(
        byte[] audioBytes,
        string referenceText,
        CancellationToken ct = default);
}

public sealed class AzurePronunciationAssessmentService : IAzurePronunciationAssessmentService
{
    private readonly string _subscriptionKey;
    private readonly string _region;
    private readonly string _tempDir = Path.GetTempPath();
    private readonly ILogger<AzurePronunciationAssessmentService> _log;

    public AzurePronunciationAssessmentService(
        IConfiguration cfg,
        ILogger<AzurePronunciationAssessmentService> log)
    {
        _subscriptionKey = cfg["AzureSpeech:SubscriptionKey"]
            ?? throw new InvalidOperationException("AzureSpeech:SubscriptionKey is not configured.");
        _region = cfg["AzureSpeech:Region"]
            ?? throw new InvalidOperationException("AzureSpeech:Region is not configured.");
        _log = log;
    }

    public async Task<LetterAssessmentResult> AssessAsync(
        byte[] audioBytes,
        string referenceText,
        CancellationToken ct = default)
    {
        var id      = Guid.NewGuid().ToString("N")[..8];
        var rawPath = Path.Combine(_tempDir, $"pa_{id}.raw");
        var wavPath = Path.Combine(_tempDir, $"pa_{id}.wav");

        try
        {
            await File.WriteAllBytesAsync(rawPath, audioBytes, ct);
            await RunFfmpegAsync(rawPath, wavPath, ct);

            var assessConfig = new PronunciationAssessmentConfig(
                referenceText,
                GradingSystem.HundredMark,
                Granularity.Phoneme,
                enableMiscue: false);

            var speechConfig = SpeechConfig.FromSubscription(_subscriptionKey, _region);
            speechConfig.SpeechRecognitionLanguage = "ar-SA";

            using var audioConfig = AudioConfig.FromWavFileInput(wavPath);
            using var recognizer  = new SpeechRecognizer(speechConfig, audioConfig);
            assessConfig.ApplyTo(recognizer);

            var speechResult = await recognizer.RecognizeOnceAsync();

            if (speechResult.Reason == ResultReason.Canceled)
            {
                var c = CancellationDetails.FromResult(speechResult);
                throw new InvalidOperationException(
                    $"Azure Speech cancelled ({c.Reason}): {c.ErrorDetails}");
            }

            var assessment = PronunciationAssessmentResult.FromResult(speechResult);

            var words = assessment.Words
                .Select(w => new WordAssessment(
                    w.Word,
                    w.AccuracyScore,
                    w.Phonemes
                      .Select(p => new PhonemeScore(p.Phoneme, p.AccuracyScore))
                      .ToList()))
                .ToList();

            var result = new LetterAssessmentResult(
                RecognizedText:     speechResult.Text,
                AccuracyScore:      assessment.AccuracyScore,
                FluencyScore:       assessment.FluencyScore,
                CompletenessScore:  assessment.CompletenessScore,
                PronunciationScore: assessment.PronunciationScore,
                IsAccepted:         assessment.AccuracyScore >= 60,
                Words:              words);

            _log.LogInformation(
                "Assessment '{Ref}': acc={Acc:F1} flu={Flu:F1} comp={Comp:F1} pron={Pron:F1}",
                referenceText, result.AccuracyScore, result.FluencyScore,
                result.CompletenessScore, result.PronunciationScore);

            return result;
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
