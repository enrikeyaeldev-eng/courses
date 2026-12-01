using AiGateway.Observability;

namespace AiGateway.Tests.Lab11;

/// <summary>
/// YOUR review tests for MonthlyBudgetGuard (Module 11, step 11.2).
/// The agent's PR came with only the first test below, and it passes. Add tests — one per spec rule — until
/// `dotnet run tools/lab.cs -- check 11.2` says every planted defect is caught. Then fix the class.
/// </summary>
[Trait("Lab", "11"), Trait("Step", "11.2"), Trait("Owner", "learner")]
public class MyBudgetGuardTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

    private static MonthlyBudgetGuard Guard(InMemoryUsageStore store, TimeProvider? time = null) =>
        new(store, new Dictionary<string, decimal> { ["team-a"] = 10m, ["team-b"] = 10m }, time ?? new FixedTimeProvider(Now));

    [Fact]
    public void Allows_spending_well_under_the_budget()
    {
        var store = new InMemoryUsageStore();
        store.Record(new UsageRecord(Now.AddDays(-1), "team-a", "m", 0, 0, 2m));
        Assert.True(Guard(store).CanSpend("team-a", 1m));
    }

    // TODO LAB 11.2: add your tests here.
}
