using AiGateway.Observability;

namespace AiGateway.Tests.Lab11;

/// <summary>
/// Reference answer for the review kata: one test per rule in the spec. Each test fails on exactly one planted defect.
/// </summary>
[Trait("Lab", "11"), Trait("Step", "11.2"), Trait("Owner", "learner")]
public class MyBudgetGuardTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

    private static MonthlyBudgetGuard Guard(InMemoryUsageStore store, TimeProvider? time = null) =>
        new(store, new Dictionary<string, decimal> { ["team-a"] = 10m, ["team-b"] = 10m }, time ?? new FixedTimeProvider(Now));

    private static UsageRecord Spend(string client, decimal usd, DateTimeOffset at) => new(at, client, "m", 0, 0, usd);

    [Fact]
    public void Allows_spending_well_under_the_budget()
    {
        var store = new InMemoryUsageStore();
        store.Record(Spend("team-a", 2m, Now.AddDays(-1)));
        Assert.True(Guard(store).CanSpend("team-a", 1m));
    }

    [Fact] // spec: "less than or equal to the budget"
    public void Spending_exactly_the_remaining_budget_is_allowed()
    {
        var store = new InMemoryUsageStore();
        store.Record(Spend("team-a", 6m, Now.AddDays(-1)));
        Assert.True(Guard(store).CanSpend("team-a", 4m));
    }

    [Fact] // spec: default-deny
    public void Clients_without_a_budget_are_denied() =>
        Assert.False(Guard(new InMemoryUsageStore()).CanSpend("intruder", 0.01m));

    [Fact] // spec: "THIS client's usage records"
    public void Another_clients_spending_does_not_count()
    {
        var store = new InMemoryUsageStore();
        store.Record(Spend("team-b", 9.5m, Now.AddHours(-1)));
        Assert.True(Guard(store).CanSpend("team-a", 5m));
    }

    [Fact] // spec: "calendar month in UTC"
    public void Month_starts_at_midnight_utc_not_server_local_time()
    {
        var mexicoCity = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
        var justAfterUtcMidnight = new DateTimeOffset(2026, 12, 1, 2, 0, 0, TimeSpan.Zero); // still Nov 30 in Mexico City
        var store = new InMemoryUsageStore();
        store.Record(Spend("team-a", 9m, new DateTimeOffset(2026, 11, 30, 22, 0, 0, TimeSpan.Zero))); // last month (UTC)
        Assert.True(Guard(store, new FixedTimeProvider(justAfterUtcMidnight, mexicoCity)).CanSpend("team-a", 5m));
    }

    [Fact] // spec: negative estimate is a programming error
    public void Negative_estimates_throw() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard(new InMemoryUsageStore()).CanSpend("team-a", -1m));
}
