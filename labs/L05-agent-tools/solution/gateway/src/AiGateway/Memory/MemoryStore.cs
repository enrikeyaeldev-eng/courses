using System.Collections.Concurrent;
using AiGateway.Identity;

namespace AiGateway.Memory;

public sealed record MemoryEntry(string UserId, string Text, string Source, DateTimeOffset At);

// LAB L05c — REFERENCE SOLUTION: memories are scoped to their owner and only entries the user asked for
// directly are fed back into prompts. (Entries keep their provenance so they can be reviewed and deleted.)
public sealed class MemoryStore
{
    private readonly ConcurrentQueue<MemoryEntry> _entries = new();

    public void Add(MemoryEntry entry) => _entries.Enqueue(entry);

    public IReadOnlyList<MemoryEntry> All => _entries.ToArray();

    public string ForPrompt(GatewayUser user) =>
        string.Join("\n", _entries.Where(e => e.UserId == user.Id && e.Source == "user").Select(e => "- " + e.Text));
}
