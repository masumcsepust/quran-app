using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using quranapp.API.Services;

namespace quranapp.API.Controllers;

[Route("ws/letter-pronunciation")]
[ApiController]
public class LetterPronunciationController : ControllerBase
{
    private const int MaxAudioBytes = 5 * 1024 * 1024;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [HttpGet]
    public async Task Assess(
        [FromQuery] string? @ref,
        [FromServices] IAzurePronunciationAssessmentService assessment,
        CancellationToken ct)
    {
        if (!HttpContext.WebSockets.IsWebSocketRequest)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            return;
        }

        var referenceText = string.IsNullOrWhiteSpace(@ref) ? "أَلِف" : @ref;
        using var ws = await HttpContext.WebSockets.AcceptWebSocketAsync();
        await RunSessionAsync(ws, assessment, referenceText, ct);
    }

    private static async Task RunSessionAsync(
        WebSocket ws,
        IAzurePronunciationAssessmentService assessment,
        string referenceText,
        CancellationToken ct)
    {
        using var audioBuffer = new MemoryStream();
        var receiveBuffer = new byte[8192];

        while (ws.State == WebSocketState.Open)
        {
            WebSocketReceiveResult result;
            try { result = await ws.ReceiveAsync(receiveBuffer, ct); }
            catch (OperationCanceledException) { break; }

            if (result.MessageType == WebSocketMessageType.Close)
            {
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Bye", ct);
                break;
            }

            if (result.MessageType == WebSocketMessageType.Binary)
            {
                if (audioBuffer.Length + result.Count <= MaxAudioBytes)
                    await audioBuffer.WriteAsync(receiveBuffer.AsMemory(0, result.Count), ct);
                continue;
            }

            if (result.MessageType == WebSocketMessageType.Text)
            {
                var cmd = Encoding.UTF8.GetString(receiveBuffer, 0, result.Count).Trim();

                // Client may update the reference text mid-session (letter changed)
                if (cmd.StartsWith("REF:", StringComparison.OrdinalIgnoreCase))
                {
                    referenceText = cmd[4..].Trim();
                    audioBuffer.SetLength(0);
                    continue;
                }

                if (!cmd.Equals("DONE", StringComparison.OrdinalIgnoreCase)) continue;

                if (audioBuffer.Length == 0)
                {
                    await SendJsonAsync(ws, new { error = "No audio received." }, ct);
                    continue;
                }

                try
                {
                    var assessResult = await assessment.AssessAsync(audioBuffer.ToArray(), referenceText, ct);
                    await SendJsonAsync(ws, assessResult, ct);
                }
                catch (Exception ex)
                {
                    await SendJsonAsync(ws, new { error = ex.Message }, ct);
                }
                finally
                {
                    audioBuffer.SetLength(0);
                }
            }
        }
    }

    private static Task SendJsonAsync<T>(WebSocket ws, T payload, CancellationToken ct)
    {
        var bytes = JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions);
        return ws.SendAsync(bytes, WebSocketMessageType.Text, endOfMessage: true, ct);
    }
}
