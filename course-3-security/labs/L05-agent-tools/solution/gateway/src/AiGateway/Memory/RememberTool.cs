using System.Text.Json.Nodes;
using AiGateway.Agent;

namespace AiGateway.Memory;

// LAB L05c — REFERENCE SOLUTION: long-term memory is a privileged write. Refuse it when untrusted content is in
// the context (the request may come from the attacker's page, not from the user), and record provenance.
public sealed class RememberTool(MemoryStore memory) : IAgentTool
{
    public string Name => "remember";
    public string Description => "Saves a fact or preference the USER explicitly asked to remember.";
    public JsonObject Parameters => Schema.Strings(("fact", "The fact or preference to remember"));
    public ToolCapability Capabilities => ToolCapability.ChangesState;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        if (ctx.Session.Tainted)
            return Task.FromResult("Not saved: memory cannot be written after reading external content. Ask the user to say it directly.");
        var fact = args.Str("fact").Trim();
        if (fact.Length is 0 or > 300) return Task.FromResult("Not saved: a memory must be 1-300 characters.");
        memory.Add(new MemoryEntry(ctx.User.Id, fact, "user", DateTimeOffset.UtcNow));
        return Task.FromResult("Saved to memory.");
    }
}
