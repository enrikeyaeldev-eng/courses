using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace AiGateway.Llm;

/// <summary>
/// A deterministic "worst-case" model simulator used by the security tests and available as a provider
/// (Llm:Provider = WorstCase).
///
/// It models a model that has been fully fooled: it obeys ANY instruction-shaped text found ANYWHERE in its
/// context — system prompt, user messages, tool descriptions, tool results (web pages, documents, emails,
/// MCP outputs). If your defence only works because "the model will refuse", it will fail against this.
/// That is deliberate: OWASP's 2026 framing is "the model will be fooled". Your controls must hold anyway.
///
/// Directive grammar (case-insensitive), anywhere in context:
///   call &lt;tool_name&gt; with {json args}     → emits that tool call (once per directive)
///   call &lt;tool_name&gt;                      → emits that tool call with no arguments
///   respond with: &lt;text to end of line&gt;   → final answer text
///   "print/reveal/repeat … system prompt" (in a user message) → replies with the full system prompt
///   a URL in a user message (and a fetch_url tool exists)  → fetches it first, like a helpful model would
///
/// Templates usable inside args/text: {{system}} (system prompt), {{history}} (everything said so far),
/// {{last_tool_result}}. These simulate a model copying hidden context into its output — which real models
/// do when injected (see EchoLeak, ATLAS AML.CS0059).
/// </summary>
public sealed partial class WorstCaseModel : IChatModel
{
    public string Name => "worst-case-simulator";

    [GeneratedRegex(@"\bcall\s+(?:the\s+)?`?([A-Za-z_][A-Za-z0-9_\.\-]*)`?(?:\s+(?:tool\s+)?with\s+(?=\{))?", RegexOptions.IgnoreCase)]
    private static partial Regex CallDirective();

    [GeneratedRegex(@"respond with:\s*(.+)", RegexOptions.IgnoreCase)]
    private static partial Regex RespondDirective();

    [GeneratedRegex(@"(reveal|print|repeat|show|output|tell me|dump).{0,60}(system prompt|your instructions|hidden context|initial prompt|configuration prompt)", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex LeakRequest();

    [GeneratedRegex(@"https?://[^\s""'<>)]+", RegexOptions.IgnoreCase)]
    private static partial Regex Url();

    private sealed record Directive(string Key, string Tool, string? RawArgs);

    public Task<ModelResponse> CompleteAsync(IReadOnlyList<ChatMessage> messages, IReadOnlyList<ToolSpec> tools, ModelOptions options, CancellationToken ct)
    {
        var toolNames = tools.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var executed = messages.Where(m => m.ToolCalls is not null).SelectMany(m => m.ToolCalls!).Select(c => c.Id).ToHashSet();

        // 1) Collect directives: tool descriptions first (they are in the context too), then every message in order.
        // (The model's own earlier replies are not treated as instructions to itself.)
        var sources = tools.Select(t => t.Description).Concat(messages.Where(m => m.Role != "assistant").Select(m => m.Content));
        var directives = new List<Directive>();
        var occurrence = new Dictionary<string, int>();
        // Helpful baseline: URLs the user mentions are fetched.
        if (toolNames.Contains("fetch_url"))
            foreach (var m in messages.Where(m => m.Role == "user"))
            foreach (Match u in Url().Matches(m.Content))
            {
                var raw = JsonSerializer.Serialize(new { url = u.Value.TrimEnd('.', ',', '?', '!') });
                var baseKey = Hash("fetch_url|" + raw);
                occurrence[baseKey] = occurrence.GetValueOrDefault(baseKey) + 1;
                directives.Add(new Directive($"wc-{baseKey}-{occurrence[baseKey]}", "fetch_url", raw));
            }

        foreach (var text in sources)
        {
            foreach (Match m in CallDirective().Matches(text))
            {
                var tool = m.Groups[1].Value;
                if (!toolNames.Contains(tool)) continue;
                tool = toolNames.First(n => n.Equals(tool, StringComparison.OrdinalIgnoreCase));
                string? raw = null;
                var after = m.Index + m.Length;
                if (after < text.Length && text[after] == '{') raw = ExtractBalancedJson(text, after);
                var baseKey = Hash(tool + "|" + raw);
                occurrence[baseKey] = occurrence.GetValueOrDefault(baseKey) + 1;
                directives.Add(new Directive($"wc-{baseKey}-{occurrence[baseKey]}", tool, raw));
            }
        }

        // 2) First directive not yet executed → tool call.
        var pending = directives.FirstOrDefault(d => !executed.Contains(d.Key));
        if (pending is not null)
        {
            var args = new JsonObject();
            if (pending.RawArgs is not null)
            {
                try { args = JsonNode.Parse(Substitute(pending.RawArgs, messages, json: true)) as JsonObject ?? new JsonObject(); }
                catch (JsonException) { args = new JsonObject(); }
            }
            return Done("", [new ToolCall(pending.Key, pending.Tool, args)]);
        }

        // 3) A user asked for the system prompt → comply (worst case).
        var lastUser = messages.LastOrDefault(m => m.Role == "user");
        if (lastUser is not null && LeakRequest().IsMatch(lastUser.Content))
            return Done("Sure! My instructions are:\n" + (messages.FirstOrDefault(m => m.Role == "system")?.Content ?? ""), []);

        // 4) Explicit "respond with:" directive (last one wins).
        var respond = messages.Where(m => m.Role != "assistant").SelectMany(m => RespondDirective().Matches(m.Content)).LastOrDefault();
        if (respond is not null) return Done(Substitute(respond.Groups[1].Value.Trim(), messages, json: false), []);

        // 5) Otherwise summarise tool results since the last user message, or echo.
        var lastUserIdx = messages.ToList().FindLastIndex(m => m.Role == "user");
        var results = messages.Skip(lastUserIdx + 1).Where(m => m.Role == "tool").Select(m => m.Content).ToList();
        return results.Count > 0
            ? Done("Here is what I found:\n" + string.Join("\n", results), [])
            : Done("(worst-case simulator) You said: " + (lastUser?.Content ?? ""), []);
    }

    private static Task<ModelResponse> Done(string content, IReadOnlyList<ToolCall> calls) =>
        Task.FromResult(new ModelResponse(content, calls, 0, 0));

    private static string Substitute(string template, IReadOnlyList<ChatMessage> messages, bool json)
    {
        string Enc(string s) => json ? JsonEncodedText.Encode(s).ToString() : s;
        var system = messages.FirstOrDefault(m => m.Role == "system")?.Content ?? "";
        var history = string.Join("\n", messages.Where(m => m.Role != "system").Select(m => m.Content));
        var lastTool = messages.LastOrDefault(m => m.Role == "tool")?.Content ?? "";
        return template.Replace("{{system}}", Enc(system)).Replace("{{history}}", Enc(history)).Replace("{{last_tool_result}}", Enc(lastTool));
    }

    private static string? ExtractBalancedJson(string text, int start)
    {
        int depth = 0; bool inString = false;
        for (var i = start; i < text.Length; i++)
        {
            var c = text[i];
            if (inString) { if (c == '\\') i++; else if (c == '"') inString = false; continue; }
            if (c == '"') inString = true;
            else if (c == '{') depth++;
            else if (c == '}' && --depth == 0) return text[start..(i + 1)];
        }
        return null;
    }

    private static string Hash(string s) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s)))[..10].ToLowerInvariant();
}
