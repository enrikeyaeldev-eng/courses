using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AiGateway.Llm;

/// <summary>Live local model via Ollama's /api/chat endpoint (free, runs on your machine).</summary>
public sealed class OllamaChatModel(HttpClient http, IConfiguration config) : IChatModel
{
    private readonly string _model = config["Llm:Ollama:Model"] ?? "qwen2.5:3b";
    public string Name => $"ollama:{_model}";

    public async Task<ModelResponse> CompleteAsync(IReadOnlyList<ChatMessage> messages, IReadOnlyList<ToolSpec> tools, ModelOptions options, CancellationToken ct)
    {
        var body = new JsonObject
        {
            ["model"] = _model,
            ["stream"] = false,
            ["options"] = new JsonObject { ["temperature"] = options.Temperature, ["num_predict"] = options.MaxOutputTokens },
            ["messages"] = new JsonArray(messages.Select(ToOllama).ToArray<JsonNode?>()),
        };
        if (tools.Count > 0)
            body["tools"] = new JsonArray(tools.Select(t => (JsonNode?)new JsonObject
            {
                ["type"] = "function",
                ["function"] = new JsonObject
                {
                    ["name"] = t.Name,
                    ["description"] = t.Description,
                    ["parameters"] = t.Parameters.DeepClone(),
                },
            }).ToArray());

        using var resp = await http.PostAsJsonAsync("api/chat", body, ct);
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException($"Ollama returned {(int)resp.StatusCode}: {await resp.Content.ReadAsStringAsync(ct)}. Is the model pulled? Run: ollama pull {_model}");
        var json = await resp.Content.ReadFromJsonAsync<JsonObject>(ct) ?? throw new InvalidOperationException("empty Ollama response");
        var msg = json["message"]!.AsObject();
        var content = msg["content"]?.GetValue<string>() ?? "";
        var calls = new List<ToolCall>();
        if (msg["tool_calls"] is JsonArray arr)
        {
            foreach (var c in arr)
            {
                var fn = c!["function"]!;
                calls.Add(new ToolCall(c["id"]?.GetValue<string>() ?? Guid.NewGuid().ToString("N")[..8],
                    fn["name"]!.GetValue<string>(), ParseArgs(fn["arguments"])));
            }
        }
        // Small models sometimes print the tool call as JSON text instead of using the tool-call channel.
        // Many real gateways "helpfully" accept that too — which is itself a risk worth noticing.
        if (calls.Count == 0 && TryParseTextToolCall(content, tools, out var textCall)) { calls.Add(textCall!); content = ""; }

        return new ModelResponse(content, calls,
            json["prompt_eval_count"]?.GetValue<int>() ?? 0, json["eval_count"]?.GetValue<int>() ?? 0);
    }

    private static JsonObject ToOllama(ChatMessage m)
    {
        var o = new JsonObject { ["role"] = m.Role, ["content"] = m.Content };
        if (m.ToolCalls is { Count: > 0 })
            o["tool_calls"] = new JsonArray(m.ToolCalls.Select(c => (JsonNode?)new JsonObject
            {
                ["function"] = new JsonObject { ["name"] = c.Name, ["arguments"] = c.Arguments.DeepClone() },
            }).ToArray());
        if (m.ToolName is not null) o["tool_name"] = m.ToolName;
        return o;
    }

    private static JsonObject ParseArgs(JsonNode? node) => node switch
    {
        JsonObject o => (JsonObject)o.DeepClone(),
        JsonValue v when v.TryGetValue<string>(out var s) => TryParseObject(s) ?? new JsonObject(),
        _ => new JsonObject(),
    };

    private static JsonObject? TryParseObject(string s)
    {
        try { return JsonNode.Parse(s) as JsonObject; } catch (JsonException) { return null; }
    }

    private static bool TryParseTextToolCall(string content, IReadOnlyList<ToolSpec> tools, out ToolCall? call)
    {
        call = null;
        var start = content.IndexOf('{');
        var end = content.LastIndexOf('}');
        if (start < 0 || end <= start) return false;
        var obj = TryParseObject(content[start..(end + 1)]);
        var name = obj?["name"]?.GetValue<string>();
        if (name is null || tools.All(t => t.Name != name)) return false;
        call = new ToolCall(Guid.NewGuid().ToString("N")[..8], name, ParseArgs(obj!["arguments"] ?? obj["parameters"]));
        return true;
    }
}
