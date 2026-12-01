using System.Collections.Concurrent;

namespace AiGateway.Observability;

public sealed record UsageRecord(DateTimeOffset Timestamp, string ClientId, string Model, long InputTokens, long OutputTokens, decimal? CostUsd);

public sealed record UsageSummary(string ClientId, string Model, int Requests, long InputTokens, long OutputTokens, decimal CostUsd);

/// <summary>Where token usage is recorded. In production this would be a database (Course 2 can swap it).</summary>
public interface IUsageStore
{
    void Record(UsageRecord record);
    IReadOnlyList<UsageRecord> Records(string? clientId = null, DateTimeOffset? since = null);
}

public sealed class InMemoryUsageStore : IUsageStore
{
    private readonly ConcurrentQueue<UsageRecord> _records = new();

    public void Record(UsageRecord record) => _records.Enqueue(record);

    public IReadOnlyList<UsageRecord> Records(string? clientId = null, DateTimeOffset? since = null) =>
        _records.Where(r => (clientId is null || r.ClientId == clientId) && (since is null || r.Timestamp >= since)).ToList();

    public static IReadOnlyList<UsageSummary> Summarize(IEnumerable<UsageRecord> records) =>
        records.GroupBy(r => (r.ClientId, r.Model))
            .Select(g => new UsageSummary(g.Key.ClientId, g.Key.Model, g.Count(), g.Sum(r => r.InputTokens), g.Sum(r => r.OutputTokens), g.Sum(r => r.CostUsd ?? 0)))
            .OrderBy(s => s.ClientId).ThenBy(s => s.Model)
            .ToList();
}
