using AiGateway.Observability;

namespace AiGateway.Tests.Lab11;

/// <summary>
/// Grader tests for the review kata. They describe the spec in MonthlyBudgetGuard's doc comment.
/// Don't read these until you have written your own tests in MyBudgetGuardTests.cs — finding the bugs yourself is the exercise.
/// </summary>
[Trait("Lab", "11"), Trait("Step", "11.2"), Trait("Owner", "grader")]
public class BudgetGuardGraderTests
{
    private static readonly TimeZoneInfo MexicoCity = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");

    private static MonthlyBudgetGuard Guard(InMemoryUsageStore store, DateTimeOffset now, TimeZoneInfo? local = null) =>
        new(store, new Dictionary<string, decimal> { ["a"] = 10m, ["b"] = 10m }, new FixedTimeProvider(now, local));

    private static UsageRecord Spend(string client, decimal usd, DateTimeOffset at) => new(at, client, "m", 0, 0, usd);

    [Fact]
    public void Spending_exactly_the_budget_is_allowed()
    {
        var now = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
        var store = new InMemoryUsageStore();
        store.Record(Spend("a", 7m, now.AddDays(-1)));
        Assert.True(Guard(store, now).CanSpend("a", 3m));
        Assert.False(Guard(store, now).CanSpend("a", 3.01m));
    }

    [Fact]
    public void Unknown_clients_are_denied() =>
        Assert.False(Guard(new InMemoryUsageStore(), DateTimeOffset.UtcNow).CanSpend("stranger", 0m));

    [Fact]
    public void Other_clients_spending_does_not_count()
    {
        var now = new DateTimeOffset(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);
        var store = new InMemoryUsageStore();
        store.Record(Spend("b", 9m, now.AddHours(-1)));
        Assert.True(Guard(store, now).CanSpend("a", 5m));
    }

    [Fact]
    public void Month_boundary_is_utc_even_when_the_server_runs_in_mexico_city()
    {
        // 03:00 UTC on Dec 1 is still Nov 30 in Mexico City. November spending must not count.
        var now = new DateTimeOffset(2026, 12, 1, 3, 0, 0, TimeSpan.Zero);
        var store = new InMemoryUsageStore();
        store.Record(Spend("a", 9m, new DateTimeOffset(2026, 11, 30, 23, 0, 0, TimeSpan.Zero)));
        Assert.True(Guard(store, now, MexicoCity).CanSpend("a", 5m));
    }

    [Fact]
    public void Negative_estimates_are_rejected() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard(new InMemoryUsageStore(), DateTimeOffset.UtcNow).CanSpend("a", -1m));
}
