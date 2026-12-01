using System.Text.Json;
using Microsoft.Extensions.AI;

namespace AiGateway.Chat;

/// <summary>
/// Module 03. Server-Sent Events (SSE): a plain HTTP response that stays open and sends
/// "data: ...\n\n" blocks as they become available. Browsers read it with EventSource or fetch().
/// </summary>
public static class SseWriter
{
    // Relaxed escaping keeps "¡Hola!" readable; safe here because SSE is not HTML.
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>
    /// Writes a chat stream as SSE:
    /// - Headers: Content-Type "text/event-stream", Cache-Control "no-cache".
    /// - For every update with non-empty Text: <c>data: {"delta":"&lt;text&gt;"}</c> + blank line, then flush
    ///   (so the client sees it immediately).
    /// - At the end: <c>event: done</c> + <c>data: {"finishReason":"&lt;last finish reason or null&gt;"}</c> + blank line.
    /// - If <paramref name="cancellationToken"/> fires (client disconnected), stop quietly: no exception escapes.
    /// Use camelCase JSON (the <see cref="Json"/> options above).
    /// </summary>
    public static async Task WriteAsync(HttpResponse response, IAsyncEnumerable<ChatResponseUpdate> updates, CancellationToken cancellationToken)
    {
        // >>> LAB 03.3: set headers, stream deltas, finish with a done event.
        response.ContentType = "text/event-stream";
        response.Headers.CacheControl = "no-cache";
        string? finishReason = null;
        try
        {
            await foreach (var update in updates.WithCancellation(cancellationToken))
            {
                if (update.FinishReason is { } fr) finishReason = fr.Value;
                if (string.IsNullOrEmpty(update.Text)) continue;
                await response.WriteAsync($"data: {JsonSerializer.Serialize(new { delta = update.Text }, Json)}\n\n", cancellationToken);
                await response.Body.FlushAsync(cancellationToken);
            }
            await response.WriteAsync($"event: done\ndata: {JsonSerializer.Serialize(new { finishReason }, Json)}\n\n", cancellationToken);
            await response.Body.FlushAsync(cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Client went away. Nothing to do: stopping the enumeration also cancels the upstream model call.
        }
        // <<< LAB 03.3
    }
}
