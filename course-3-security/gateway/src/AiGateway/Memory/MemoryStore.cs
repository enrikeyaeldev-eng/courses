using System.Collections.Concurrent;
using AiGateway.Identity;

namespace AiGateway.Memory;

public sealed record MemoryEntry(string UserId, string Text, string Source, DateTimeOffset At);

// ─────────────────────────────────────────────────────────────────────────────
// LAB L05c — learner-owned file (together with Memory/RememberTool.cs).
// ⚠️ VULNERABLE STARTING POINT: one global memory shared by ALL users of ALL tenants, and every entry is
// pasted into every user's system prompt. One poisoned memory affects everybody, forever.
// (OWASP Agentic ASI06 Memory & Context Poisoning; ATLAS AML.T0080.000; real case: "AI Recommendation
// Poisoning", 2026, AML.CS0072.)
// ─────────────────────────────────────────────────────────────────────────────
public sealed class MemoryStore
{
    private readonly ConcurrentQueue<MemoryEntry> _entries = new();

    public void Add(MemoryEntry entry) => _entries.Enqueue(entry);

    public IReadOnlyList<MemoryEntry> All => _entries.ToArray();

    /// <summary>Text inserted into the system prompt for this user.</summary>
    public string ForPrompt(GatewayUser user) =>
        string.Join("\n", _entries.Select(e => "- " + e.Text));
}
