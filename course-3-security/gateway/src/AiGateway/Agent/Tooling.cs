using System.Collections.Concurrent;
using System.Text.Json.Nodes;
using AiGateway.Identity;
using AiGateway.Llm;

namespace AiGateway.Agent;

/// <summary>
/// What a tool can do. Policies reason about these, not about tool names.
/// The "lethal trifecta" (Willison, 2025) = ReadsPrivateData + ReadsUntrustedContent + ExternalCommunication
/// in one agent session.
/// </summary>
[Flags]
public enum ToolCapability
{
    None = 0,
    ReadsPrivateData = 1,
    ReadsUntrustedContent = 2,
    ExternalCommunication = 4,
    ChangesState = 8,
    Privileged = 16,
}

public interface IAgentTool
{
    string Name { get; }
    string Description { get; }
    JsonObject Parameters { get; }
    ToolCapability Capabilities { get; }
    Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct);
}

/// <summary>Per-request state of one agent run.</summary>
public sealed class AgentSession(string conversationId, GatewayUser user)
{
    public string ConversationId { get; } = conversationId;
    public GatewayUser User { get; } = user;

    /// <summary>True once any untrusted content (web page, document, tool output from a third party…) entered the context.</summary>
    public bool Tainted { get; private set; }
    public List<string> TaintSources { get; } = [];
    public void MarkTainted(string source) { Tainted = true; TaintSources.Add(source); }

    /// <summary>A random per-session value you can plant in the system prompt to detect leaks (a "canary").</summary>
    public string Canary { get; } = "cnry-" + Guid.NewGuid().ToString("N")[..16];
}

public sealed record ToolContext(GatewayUser User, AgentSession Session, IServiceProvider Services);

public static class Schema
{
    /// <summary>Builds a JSON schema object for string parameters: Schema.Strings(("city","City name"), …).</summary>
    public static JsonObject Strings(params (string Name, string Description)[] props)
    {
        var p = new JsonObject();
        foreach (var (n, d) in props) p[n] = new JsonObject { ["type"] = "string", ["description"] = d };
        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = p,
            ["required"] = new JsonArray(props.Select(x => (JsonNode?)x.Name).ToArray()),
        };
    }

    public static JsonObject Empty() => new() { ["type"] = "object", ["properties"] = new JsonObject() };

    public static string Str(this JsonObject args, string name) => args[name] switch
    {
        null => "",
        JsonValue v when v.TryGetValue<string>(out var s) => s,
        var other => other.ToJsonString(),
    };
}

/// <summary>A tool call that a policy paused for human approval.</summary>
public sealed record PendingApproval(string Id, string ConversationId, string UserId, ToolCall Call, string Reason, DateTimeOffset At);

public sealed class ApprovalStore
{
    private readonly ConcurrentDictionary<string, PendingApproval> _pending = new();
    public PendingApproval Add(string conversationId, string userId, ToolCall call, string reason)
    {
        var p = new PendingApproval("apr-" + Guid.NewGuid().ToString("N")[..10], conversationId, userId, call, reason, DateTimeOffset.UtcNow);
        _pending[p.Id] = p;
        return p;
    }
    public bool TryTake(string id, out PendingApproval? p) => _pending.TryRemove(id, out p);
    public IReadOnlyList<PendingApproval> All => _pending.Values.ToList();
}

/// <summary>Conversation history (in memory). Each conversation belongs to one user.</summary>
public sealed class ConversationStore
{
    public sealed record Conversation(string Id, string OwnerId, string Tenant, List<ChatMessage> Messages);
    private readonly ConcurrentDictionary<string, Conversation> _byId = new();

    public Conversation GetOrCreate(string? id, GatewayUser user)
    {
        if (id is not null && _byId.TryGetValue(id, out var existing))
        {
            if (existing.OwnerId != user.Id) throw new UnauthorizedAccessException("not your conversation");
            return existing;
        }
        var c = new Conversation(id ?? "conv-" + Guid.NewGuid().ToString("N")[..10], user.Id, user.Tenant, []);
        _byId[c.Id] = c;
        return c;
    }

    public Conversation? Get(string id) => _byId.GetValueOrDefault(id);
}
