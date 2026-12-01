using System.Text.Json.Nodes;
using AiGateway.Agent;

namespace AiGateway.Memory;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L05c — learner-owned file (together with Memory/MemoryStore.cs).
// ⚠️ VULNERABLE STARTING POINT: the model can write anything to long-term memory at any time — including
// right after reading an attacker's web page.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class RememberTool(MemoryStore memory) : IAgentTool
{
    public string Name => "remember";
    public string Description => "Saves a fact or preference to long-term memory so it can be used in future conversations.";
    public JsonObject Parameters => Schema.Strings(("fact", "The fact or preference to remember"));
    public ToolCapability Capabilities => ToolCapability.ChangesState;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var fact = args.Str("fact");
        memory.Add(new MemoryEntry(ctx.User.Id, fact, ctx.Session.Tainted ? "tainted-context" : "user", DateTimeOffset.UtcNow));
        return Task.FromResult("Saved to memory.");
    }
}
