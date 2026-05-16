using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[Route("ws/pronunciation")]
[ApiController]
public class PronunciationVerificationController : ControllerBase
{
    private const string DefaultTarget = "بِسْمِ اللَّهِ الرَّحْمَٰنِ الرَّحِيمِ";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [HttpGet]
    public async Task Verify(
        [FromQuery] string? target,
        [FromServices] IStreamingTranscriptionService transcription,
        [FromServices] IWordMatchingService matcher,
        CancellationToken ct)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var phrase = string.IsNullOrWhiteSpace(target) ? DefaultTarget : target;
        using var ws = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await RunSessionAsync(ws, transcription, matcher, phrase, ct);
    }

    private static async Task RunSessionAsync(
        WebSocket ws,
        IStreamingTranscriptionService transcription,
        IWordMatchingService matcher,
        string target,
        CancellationToken ct)
    {
        var receiveBuffer = new byte[8192];

        while (ws.State == WebSocketState.Open)
        {
            // Per-attempt audio channel: WebSocket binary frames → transcription service
            var audioChannel = Channel.CreateUnbounded<byte[]>(
                new UnboundedChannelOptions { SingleWriter = true });

            // Per-attempt send channel: all outbound messages serialised onto one writer
            var sendChannel = Channel.CreateUnbounded<byte[]>(
                new UnboundedChannelOptions { SingleReader = true });

            // Drain sendChannel → WebSocket (one active sender at a time)
            var sendTask = SendLoopAsync(ws, sendChannel.Reader, ct);

            // Stream audio chunks → Azure continuous recognition → partial callbacks
            var transcribeTask = Task.Run(() =>
                transcription.TranscribeAsync(
                    audioChannel.Reader,
                    partial =>
                    {
                        var bytes = JsonSerializer.SerializeToUtf8Bytes(
                            new { partial }, JsonOptions);
                        sendChannel.Writer.TryWrite(bytes);
                    },
                    ct), ct);

            // Receive WebSocket frames for this attempt
            var sessionCompleted = await DrainWebSocketAsync(
                ws, audioChannel.Writer, receiveBuffer, ct);

            // If WS closed without DONE, make sure the channel is marked complete
            audioChannel.Writer.TryComplete();

            // Wait for final transcript then run word matching
            try
            {
                var text         = await transcribeTask;
                var verification = matcher.Compare(text, target);
                sendChannel.Writer.TryWrite(
                    JsonSerializer.SerializeToUtf8Bytes(verification, JsonOptions));
            }
            catch (Exception ex)
            {
                sendChannel.Writer.TryWrite(
                    JsonSerializer.SerializeToUtf8Bytes(new { error = ex.Message }, JsonOptions));
            }

            sendChannel.Writer.TryComplete();
            await sendTask;

            if (!sessionCompleted) break; // WebSocket was closed mid-session
        }
    }

    // Returns true when DONE was received, false when the WebSocket closed unexpectedly.
    private static async Task<bool> DrainWebSocketAsync(
        WebSocket ws,
        ChannelWriter<byte[]> audioWriter,
        byte[] buffer,
        CancellationToken ct)
    {
        while (ws.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            try { result = await ws.ReceiveAsync(buffer, ct); }
            catch (OperationCanceledException) { return false; }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", ct);
                return false;
            }

            if (result.MessageType == WebSocketMessageType.Binary)
            {
                // Copy the slice — the buffer is reused on the next receive
                var chunk = buffer[..result.Count].ToArray();
                await audioWriter.WriteAsync(chunk, ct);
            }
            else if (result.MessageType == WebSocketMessageType.Text)
            {
                var cmd = Encoding.UTF8.GetString(buffer, 0, result.Count).Trim();
                if (cmd.Equals("DONE", StringComparison.OrdinalIgnoreCase))
                {
                    audioWriter.TryComplete();
                    return true;
                }
            }
        }

        return false;
    }

    private static async Task SendLoopAsync(
        WebSocket ws,
        ChannelReader<byte[]> messages,
        CancellationToken ct)
    {
        await foreach (var msg in messages.ReadAllAsync(ct))
        {
            if (ws.State == WebSocketState.Open)
                await ws.SendAsync(msg, WebSocketMessageType.Text, endOfMessage: true, ct);
        }
    }
}
