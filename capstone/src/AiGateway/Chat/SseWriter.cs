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
        // TODO LAB 03.3: set headers, stream deltas, finish with a done event.
        throw new NotImplementedException("LAB 03.3: set headers, stream deltas, finish with a done event.");
    }
}
