using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

/// <summary>
/// WebSocket endpoint: /ws/recite?surahId={id}
///
/// Continuous free-recitation mode — the client streams audio without
/// any DONE/NEXT/SKIP commands.  The server tracks position through the
/// surah automatically using greedy lookahead word matching and fires
/// events as words are confirmed by Azure Speech.
///
/// Server → client JSON frames:
///   { type:"ready",     surahId, totalWords, words:[{ayah,wi,text},...] }
///   { type:"partial",   text }
///   { type:"match",     cursor, newlyMatched:[{ayah,wi,text},...] }
///   { type:"ayah_done", ayah }
///   { type:"complete",  totalWords, matchedWords }
///   { type:"error",     message }
///
/// Client → server:
///   binary  — continuous audio chunks (≈200 ms WebM/Opus)
///   "STOP"  — end the session early
/// </summary>
[Route("ws/recite")]
[ApiController]
public sealed class ContinuousReciteController : ControllerBase
{
    private static readonly JsonSerializerOptions JsonOpts =
        new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    private static readonly Regex HarakatRx =
        new(@"[ً-ٰٟۖ-ۜـ]", RegexOptions.Compiled);

    [HttpGet]
    public async Task Recite(
        [FromQuery] int surahId,
        [FromServices] ISurahCacheService surahCache,
        [FromServices] IStreamingTranscriptionService transcription,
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

        // Flatten all surah words into one ordered array.
        var words = ayahs
            .SelectMany(a => a.ArabicText
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select((w, i) => (AyahNumber: a.Number, WordIndex: i, Text: w)))
            .ToArray();

        var normWords  = words.Select(w => NormalizeArabic(w.Text)).ToArray();
        var totalWords = words.Length;

        // Serialise all outbound frames through a single channel so sends are ordered.
        var sendChannel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleReader = true });
        var sendTask    = SendLoopAsync(ws, sendChannel.Reader, ct);

        sendChannel.Writer.TryWrite(Serialize(new
        {
            type       = "ready",
            surahId,
            totalWords,
            words      = words.Select(w => new { ayah = w.AyahNumber, wi = w.WordIndex, text = w.Text })
        }));

        var audioChannel = Channel.CreateUnbounded<byte[]>(new UnboundedChannelOptions { SingleWriter = true });

        var cursor     = 0;
        var cursorLock = new object();
        var done       = false;

        var transcribeTask = Task.Run(() =>
            transcription.StreamAsync(
                audioChannel.Reader,
                partial => sendChannel.Writer.TryWrite(
                    Serialize(new { type = "partial", text = partial })),
                segment =>
                {
                    if (done) return;

                    int prev, next;
                    lock (cursorLock)
                    {
                        prev   = cursor;
                        next   = AdvanceCursor(segment, normWords, prev);
                        cursor = next;
                    }

                    if (next <= prev) return;

                    var newly = Enumerable.Range(prev, next - prev)
                        .Select(i => new { ayah = words[i].AyahNumber, wi = words[i].WordIndex, text = words[i].Text })
                        .ToArray();

                    sendChannel.Writer.TryWrite(
                        Serialize(new { type = "match", cursor = next, newlyMatched = newly }));

                    // An ayah is done when the cursor passes its last word.
                    var completedAyahs = Enumerable.Range(prev, next - prev)
                        .Where(i => i + 1 >= totalWords || words[i + 1].AyahNumber != words[i].AyahNumber)
                        .Select(i => words[i].AyahNumber);

                    foreach (var ayahNum in completedAyahs)
                        sendChannel.Writer.TryWrite(Serialize(new { type = "ayah_done", ayah = ayahNum }));

                    if (next >= totalWords)
                    {
                        done = true;
                        sendChannel.Writer.TryWrite(
                            Serialize(new { type = "complete", totalWords, matchedWords = next }));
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

    // Greedy lookahead: for each spoken word try to match within the next
    // Lookahead surah words; advance cursor past the first hit found.
    private static int AdvanceCursor(string segment, string[] normWords, int cursor)
    {
        const int Lookahead = 3;

        var spoken = segment
            .Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeArabic)
            .Where(w => w.Length > 0);

        foreach (var word in spoken)
        {
            if (cursor >= normWords.Length) break;

            for (int k = 0; k < Lookahead && cursor + k < normWords.Length; k++)
            {
                if (WordsMatch(word, normWords[cursor + k]))
                {
                    cursor += k + 1;
                    break;
                }
            }
            // Spoken word had no match in lookahead window — skip it silently.
        }

        return cursor;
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
