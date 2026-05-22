using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quranapp.API.Data;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

/// WebSocket endpoint: /ws/word-check?ayahId={id}
///
/// Streams audio from the client, checks each spoken word against the
/// words stored in the Word table for the given ayah, and reports a
/// per-word correct/incorrect result in real time.
///
/// Server → client JSON frames:
///   { type:"ready",       ayahId, words:[{id,wordOrdered,textAr,textBn,textEn},...] }
///   { type:"partial",     text }
///   { type:"word_result", wordId, wordOrdered, textAr, spoken, correct, cursor }
///   { type:"complete",    totalWords, correctCount, results:[{wordId,textAr,spoken,correct},...] }
///   { type:"error",       message }
///
/// Client → server:
///   binary — audio chunks (≈200 ms WebM/Opus)
///   "STOP"  — end the session early
[Route("ws/word-check")]
[ApiController]
public sealed class WordCheckController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private static readonly Regex HarakatRx =
        new(@"[ً-ٰٟۖ-ۜـ]", RegexOptions.Compiled);

    [HttpGet]
    public async Task Check(
        [FromQuery] int ayahId,
        [FromServices] QuranAppDbContext db,
        [FromServices] IStreamingTranscriptionService transcription,
        CancellationToken ct)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var words = await db.Words
            .AsNoTracking()
            .Where(w => w.VerseId == ayahId)
            .OrderBy(w => w.WordOrdered)
            .ToListAsync(ct);

        if (words.Count == 0)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
            return;
        }

        using var ws = await HttpContext.WebSockets.AcceptWebSocketAsync();

        var normWords = words.Select(w => NormalizeArabic(w.TextAr)).ToArray();

        var sendChannel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleReader = true });
        var sendTask    = SendLoopAsync(ws, sendChannel.Reader, ct);

        sendChannel.Writer.TryWrite(Serialize(new
        {
            type   = "ready",
            ayahId,
            words  = words.Select(w => new
            {
                id          = w.Id,
                wordOrdered = w.WordOrdered,
                textAr      = w.TextAr,
                textBn      = w.TextBn,
                textEn      = w.TextEn
            })
        }));

        var audioChannel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleWriter = true });

        var cursor      = 0;
        var cursorLock  = new object();
        var done        = false;
        var results     = new List<(int WordId, string TextAr, string Spoken, bool Correct)>();
        var resultsLock = new object();

        var transcribeTask = Task.Run(() =>
            transcription.StreamAsync(
                audioChannel.Reader,
                partial => sendChannel.Writer.TryWrite(
                    Serialize(new { type = "partial", text = partial })),
                segment =>
                {
                    if (done) return;

                    var spokenTokens = segment
                        .Trim()
                        .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(NormalizeArabic)
                        .Where(t => t.Length > 0)
                        .ToList();

                    foreach (var spoken in spokenTokens)
                    {
                        int idx;
                        lock (cursorLock)
                        {
                            if (cursor >= normWords.Length) break;
                            idx = cursor;
                            cursor++;
                        }

                        var expected = normWords[idx];
                        var correct  = WordsMatch(spoken, expected);
                        var word     = words[idx];

                        lock (resultsLock)
                            results.Add((word.Id, word.TextAr, spoken, correct));

                        sendChannel.Writer.TryWrite(Serialize(new
                        {
                            type        = "word_result",
                            wordId      = word.Id,
                            wordOrdered = word.WordOrdered,
                            textAr      = word.TextAr,
                            spoken,
                            correct,
                            cursor      = idx + 1
                        }));

                        if (idx + 1 >= normWords.Length)
                        {
                            done = true;
                            List<(int WordId, string TextAr, string Spoken, bool Correct)> snap;
                            lock (resultsLock) snap = [..results];

                            sendChannel.Writer.TryWrite(Serialize(new
                            {
                                type         = "complete",
                                totalWords   = words.Count,
                                correctCount = snap.Count(r => r.Correct),
                                results      = snap.Select(r => new
                                {
                                    wordId  = r.WordId,
                                    textAr  = r.TextAr,
                                    spoken  = r.Spoken,
                                    correct = r.Correct
                                })
                            }));
                            break;
                        }
                    }
                },
                ct), ct);

        await DrainWebSocketAsync(ws, audioChannel.Writer, ct);
        audioChannel.Writer.TryComplete();

        try { await transcribeTask; }
        catch (Exception ex)
        {
            sendChannel.Writer.TryWrite(Serialize(new { type = "error", message = ex.Message }));
        }

        sendChannel.Writer.TryComplete();
        await sendTask;

        if (ws.State == WebSocketState.Open)
            await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Done", CancellationToken.None);
    }

    private static bool WordsMatch(string a, string b)
    {
        if (a == b) return true;
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
        int longer = Math.Max(a.Length, b.Length);
        int tol    = longer <= 3 ? 0 : longer <= 7 ? 1 : 2;
        return Levenshtein(a, b) <= tol;
    }

    private static string NormalizeArabic(string w)
    {
        if (string.IsNullOrWhiteSpace(w)) return string.Empty;
        return HarakatRx.Replace(w, "")
            .Replace('آ', 'ا').Replace('أ', 'ا').Replace('إ', 'ا').Replace('ٱ', 'ا')
            .Replace('ى', 'ي').Replace('ة', 'ه').Trim();
    }

    private static int Levenshtein(string s, string t)
    {
        int m = s.Length, n = t.Length;
        var d = new int[m + 1, n + 1];
        for (int i = 0; i <= m; i++) d[i, 0] = i;
        for (int j = 0; j <= n; j++) d[0, j] = j;
        for (int i = 1; i <= m; i++)
        for (int j = 1; j <= n; j++)
        {
            int cost = s[i - 1] == t[j - 1] ? 0 : 1;
            d[i, j]  = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
        }
        return d[m, n];
    }

    private static async Task DrainWebSocketAsync(
        WebSocket ws,
        ChannelWriter<byte[]> audio,
        CancellationToken ct)
    {
        var buf = new byte[8192];
        while (ws.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            try { result = await ws.ReceiveAsync(buf, ct); }
            catch (OperationCanceledException) { break; }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", CancellationToken.None);
                break;
            }

            if (result.MessageType == WebSocketMessageType.Binary)
                await audio.WriteAsync(buf[..result.Count].ToArray(), ct);
            else if (result.MessageType == WebSocketMessageType.Text)
            {
                var cmd = Encoding.UTF8.GetString(buf, 0, result.Count).Trim().ToUpperInvariant();
                if (cmd == "STOP") break;
            }
        }
    }

    private static async Task SendLoopAsync(
        WebSocket ws,
        ChannelReader<byte[]> reader,
        CancellationToken ct)
    {
        await foreach (var msg in reader.ReadAllAsync(ct))
            if (ws.State == WebSocketState.Open)
                await ws.SendAsync(msg, WebSocketMessageType.Text, endOfMessage: true, ct);
    }

    private static byte[] Serialize(object data) =>
        JsonSerializer.SerializeToUtf8Bytes(data, JsonOpts);
}
