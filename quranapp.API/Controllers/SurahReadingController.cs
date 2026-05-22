using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

/// <summary>
/// WebSocket endpoint: /ws/surah-reading?surahId={id}&amp;startAyah={n}
///
/// Server → client JSON frames:
///   { type:"session",  sessionId, surahId, totalAyahs, startAyah }
///   { type:"ayah",     number, text, translation, words[] }
///   { type:"partial",  text }
///   { type:"result",   ayahNumber, overallScore, words:[{word,matched,score}] }
///   { type:"complete", totalAyahs, completedAyahs, skippedAyahs, averageScore }
///   { type:"error",    message }
///
/// Client → server:
///   binary  — audio PCM chunks (200 ms each)
///   "DONE"  — finished recording current ayah
///   "SKIP"  — skip this ayah without scoring
///   "NEXT"  — advance to next ayah (sent after receiving "result")
///   "STOP"  — end session early
/// </summary>
[Route("ws/surah-reading")]
[ApiController]
public sealed class SurahReadingController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [HttpGet]
    public async Task Read(
        [FromQuery] int surahId,
        [FromQuery] int? startAyah,
        [FromServices] ISurahCacheService surahCache,
        [FromServices] IReadingSessionService sessionService,
        [FromServices] IStreamingTranscriptionService transcription,
        [FromServices] IWordMatchingService matcher,
        CancellationToken ct)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var ayahs = await surahCache.GetAyahsAsync(surahId, ct);
        if (ayahs.Count == 0)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        using var ws = await HttpContext.WebSockets.AcceptWebSocketAsync();

        var startIdx  = Math.Clamp((startAyah ?? 1) - 1, 0, ayahs.Count - 1);
        var sessionId = await sessionService.CreateAsync(surahId, ayahs.Count, startIdx);

        var receiveBuffer = new byte[8192];

        // Single send channel drains all outbound frames in order.
        var sendChannel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleReader = true });
        var sendTask    = SendLoopAsync(ws, sendChannel.Reader, ct);

        try
        {
            sendChannel.Writer.TryWrite(Serialize(new
            {
                type      = "session",
                sessionId,
                surahId,
                totalAyahs = ayahs.Count,
                startAyah  = ayahs[startIdx].Number
            }));

            var currentIdx = startIdx;

            while (currentIdx < ayahs.Count && ws.State == WebSocketState.Open)
            {
                var ayah  = ayahs[currentIdx];
                var words = ayah.ArabicText.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                sendChannel.Writer.TryWrite(Serialize(new
                {
                    type        = "ayah",
                    number      = ayah.Number,
                    text        = ayah.ArabicText,
                    translation = ayah.Translation,
                    words
                }));

                // Per-ayah audio pipeline
                var audioChannel  = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleWriter = true });
                var transcribeTask = Task.Run(() =>
                    transcription.TranscribeAsync(
                        audioChannel.Reader,
                        partial => sendChannel.Writer.TryWrite(
                            Serialize(new { type = "partial", text = partial })),
                        ct), ct);

                var cmd = await DrainWebSocketAsync(ws, audioChannel.Writer, receiveBuffer, ct);
                audioChannel.Writer.TryComplete();

                if (cmd is "STOP")
                {
                    DiscardTask(transcribeTask);
                    break;
                }

                AyahReadingResult ayahResult;

                if (cmd is "SKIP")
                {
                    DiscardTask(transcribeTask);
                    ayahResult = new AyahReadingResult(ayah.Number, 0, Skipped: true, []);
                }
                else // DONE
                {
                    string transcript;
                    try
                    {
                        transcript = await transcribeTask;
                    }
                    catch (Exception ex)
                    {
                        sendChannel.Writer.TryWrite(Serialize(new { type = "error", message = ex.Message }));
                        transcript = string.Empty;
                    }

                    var verification = matcher.Compare(transcript, ayah.ArabicText);
                    var wordResults  = verification.Results
                        .Select(r => new AyahWordResult(r.Expected, r.IsCorrect, r.IsCorrect ? 100.0 : 0.0))
                        .ToList();
                    var score = wordResults.Count > 0 ? wordResults.Average(w => w.Score) : 0.0;

                    ayahResult = new AyahReadingResult(ayah.Number, score, Skipped: false, wordResults);

                    sendChannel.Writer.TryWrite(Serialize(new
                    {
                        type        = "result",
                        ayahNumber  = ayah.Number,
                        overallScore = Math.Round(score, 1),
                        words       = wordResults.Select(w => new
                        {
                            word    = w.Word,
                            matched = w.Matched,
                            score   = Math.Round(w.Score, 1)
                        })
                    }));

                    // Wait for NEXT / STOP before advancing
                    var nextCmd = await WaitForCommandAsync(ws, receiveBuffer, ct);
                    if (nextCmd is "STOP")
                    {
                        await sessionService.RecordResultAsync(sessionId, ayahResult);
                        break;
                    }
                }

                await sessionService.RecordResultAsync(sessionId, ayahResult);
                currentIdx++;
            }

            // Send session summary
            if (ws.State == WebSocketState.Open)
            {
                var state     = await sessionService.GetAsync(sessionId);
                var results   = state?.Results ?? [];
                var completed = results.Where(r => !r.Skipped).ToList();

                sendChannel.Writer.TryWrite(Serialize(new
                {
                    type           = "complete",
                    totalAyahs     = ayahs.Count,
                    completedAyahs = completed.Count,
                    skippedAyahs   = results.Count(r => r.Skipped),
                    averageScore   = completed.Count > 0
                        ? Math.Round(completed.Average(r => r.OverallScore), 1)
                        : 0.0
                }));
            }
        }
        finally
        {
            sendChannel.Writer.TryComplete();
            await sendTask;
            await sessionService.DeleteAsync(sessionId);

            if (ws.State == WebSocketState.Open)
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
        }
    }

    // Receives binary audio chunks and text commands until DONE/SKIP/STOP.
    private static async Task<string> DrainWebSocketAsync(
        WebSocket ws,
        ChannelWriter<byte[]> audio,
        byte[] buffer,
        CancellationToken ct)
    {
        while (ws.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            try { result = await ws.ReceiveAsync(buffer, ct); }
            catch (OperationCanceledException) { return "STOP"; }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None);
                return "STOP";
            }

            if (result.MessageType == WebSocketMessageType.Binary)
            {
                await audio.WriteAsync(buffer[..result.Count].ToArray(), ct);
            }
            else if (result.MessageType == WebSocketMessageType.Text)
            {
                var cmd = Encoding.UTF8.GetString(buffer, 0, result.Count).Trim().ToUpperInvariant();
                if (cmd is "DONE" or "SKIP" or "STOP")
                {
                    audio.TryComplete();
                    return cmd;
                }
            }
        }
        return "STOP";
    }

    // Waits for NEXT or STOP after a result has been sent.
    private static async Task<string> WaitForCommandAsync(WebSocket ws, byte[] buffer, CancellationToken ct)
    {
        while (ws.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            try { result = await ws.ReceiveAsync(buffer, ct); }
            catch (OperationCanceledException) { return "STOP"; }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None);
                return "STOP";
            }

            if (result.MessageType == WebSocketMessageType.Text)
            {
                var cmd = Encoding.UTF8.GetString(buffer, 0, result.Count).Trim().ToUpperInvariant();
                if (cmd is "NEXT" or "STOP") return cmd;
            }
        }
        return "STOP";
    }

    private static async Task SendLoopAsync(WebSocket ws, ChannelReader<byte[]> reader, CancellationToken ct)
    {
        await foreach (var msg in reader.ReadAllAsync(ct))
        {
            if (ws.State == WebSocketState.Open)
                await ws.SendAsync(msg, WebSocketMessageType.Text, endOfMessage: true, ct);
        }
    }

    private static byte[] Serialize(object data) => JsonSerializer.SerializeToUtf8Bytes(data, JsonOpts);

    private static void DiscardTask(Task t) => t.ContinueWith(_ => { }, TaskContinuationOptions.None);
}
