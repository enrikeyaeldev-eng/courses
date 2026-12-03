using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;

namespace Gateway;

/// <summary>A model provider. The gateway routes requests to exactly one provider.</summary>
public interface IChatProvider
{
    string Name { get; }
    Task<ModelResult> CompleteAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, CancellationToken ct);

    /// <summary>Streams text pieces. When the stream ends, <paramref name="usage"/> holds the token counts.</summary>
    IAsyncEnumerable<string> StreamAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, UsageBox usage, CancellationToken ct);

    /// <summary>Returns null when healthy, otherwise a short reason.</summary>
    Task<string?> CheckAsync(CancellationToken ct);
}

/// <summary>Per-request overrides (mock only) so labs can simulate slow models deterministically.</summary>
public sealed record RequestHints(int? LatencyMs, int? StreamDelayMs, int? FailPercent = null)
{
    /// <summary>Mock only: simulate an upstream model failure for this share (0–100) of requests.</summary>
    public void MaybeFail()
    {
        if (FailPercent is > 0 && Random.Shared.Next(100) < FailPercent)
            throw new HttpRequestException("mock: simulated upstream model failure (X-Mock-Fail)");
    }
}

public sealed class UsageBox
{
    public Usage Value { get; set; } = new(0, 0);
}

public static class Tokens
{
    /// <summary>Rough, deterministic token estimate (~4 characters per token), never zero for non-empty text.</summary>
    public static int Estimate(string text) => string.IsNullOrEmpty(text) ? 0 : Math.Max(1, (text.Length + 3) / 4);

    public static int Estimate(IEnumerable<ChatMessage> messages) => messages.Sum(m => Estimate(m.Content) + 4);
}

/// <summary>Deterministic fake model: same input, same output, same token counts. Free and fast.</summary>
public sealed class MockProvider(IOptionsMonitor<MockOptions> options) : IChatProvider
{
    public string Name => "mock";

    internal static string Answer(IReadOnlyList<ChatMessage> messages)
    {
        var last = messages.LastOrDefault(m => m.Role == "user")?.Content ?? "";
        var trimmed = last.Length > 200 ? last[..200] : last;
        return $"[mock] You said: {trimmed}";
    }

    public async Task<ModelResult> CompleteAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, CancellationToken ct)
    {
        await Task.Delay(hints.LatencyMs ?? options.CurrentValue.LatencyMs, ct);
        hints.MaybeFail();
        var text = Answer(messages);
        return new ModelResult(text, new Usage(Tokens.Estimate(messages), Tokens.Estimate(text)));
    }

    public async IAsyncEnumerable<string> StreamAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, UsageBox usage, [EnumeratorCancellation] CancellationToken ct)
    {
        await Task.Delay(hints.LatencyMs ?? options.CurrentValue.LatencyMs, ct);
        var text = Answer(messages);
        var words = text.Split(' ');
        for (var i = 0; i < words.Length; i++)
        {
            if (i > 0) await Task.Delay(hints.StreamDelayMs ?? options.CurrentValue.StreamDelayMs, ct);
            yield return i == 0 ? words[i] : " " + words[i];
        }
        usage.Value = new Usage(Tokens.Estimate(messages), Tokens.Estimate(text));
    }

    public Task<string?> CheckAsync(CancellationToken ct) => Task.FromResult<string?>(null);
}

/// <summary>Real local model served by Ollama (https://ollama.com). Uses the /api/chat endpoint.</summary>
public sealed class OllamaProvider(IHttpClientFactory httpFactory) : IChatProvider
{
    public string Name => "ollama";

    private HttpClient Client => httpFactory.CreateClient("ollama");

    public async Task<ModelResult> CompleteAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, CancellationToken ct)
    {
        using var resp = await Client.PostAsJsonAsync("/api/chat", new { model, messages, stream = false }, ct);
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadFromJsonAsync<JsonObject>(ct) ?? new JsonObject();
        var text = json["message"]?["content"]?.GetValue<string>() ?? "";
        var input = json["prompt_eval_count"]?.GetValue<int>() ?? Tokens.Estimate(messages);
        var output = json["eval_count"]?.GetValue<int>() ?? Tokens.Estimate(text);
        return new ModelResult(text, new Usage(input, output));
    }

    public async IAsyncEnumerable<string> StreamAsync(string model, IReadOnlyList<ChatMessage> messages, RequestHints hints, UsageBox usage, [EnumeratorCancellation] CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = JsonContent.Create(new { model, messages, stream = true })
        };
        using var resp = await Client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();
        using var reader = new StreamReader(await resp.Content.ReadAsStreamAsync(ct));
        var collected = new System.Text.StringBuilder();
        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var json = JsonNode.Parse(line)!.AsObject();
            var piece = json["message"]?["content"]?.GetValue<string>();
            if (!string.IsNullOrEmpty(piece))
            {
                collected.Append(piece);
                yield return piece;
            }
            if (json["done"]?.GetValue<bool>() == true)
            {
                usage.Value = new Usage(
                    json["prompt_eval_count"]?.GetValue<int>() ?? Tokens.Estimate(messages),
                    json["eval_count"]?.GetValue<int>() ?? Tokens.Estimate(collected.ToString()));
            }
        }
    }

    public async Task<string?> CheckAsync(CancellationToken ct)
    {
        try
        {
            using var resp = await Client.GetAsync("/api/tags", ct);
            return resp.IsSuccessStatusCode ? null : $"ollama returned {(int)resp.StatusCode}";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return $"ollama unreachable: {ex.Message}";
        }
    }
}

internal static class Json
{
    public static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };
}
