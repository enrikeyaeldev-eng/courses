namespace AiGateway.Observability;

/// <summary>
/// Module 11 (review kata). Stops a client from spending more than its monthly budget.
/// This class was "written by an AI coding agent" from the spec below. Your job: review it, write tests that expose
/// its defects (in tests/AiGateway.Tests/Lab11/MyBudgetGuardTests.cs), then fix it.
///
/// Spec:
///  - Budgets are per calendar month in UTC (the month starts at 00:00 UTC on the 1st).
///  - Spent = sum of CostUsd (null = 0) of THIS client's usage records since the start of the month.
///  - A request is allowed if spent + estimated cost is less than or equal to the budget (spending exactly the budget is fine).
///  - A client with no configured budget is denied (default-deny).
///  - A negative estimate is a programming error: throw ArgumentOutOfRangeException.
/// </summary>
public sealed class MonthlyBudgetGuard(IUsageStore store, IReadOnlyDictionary<string, decimal> monthlyBudgetsUsd, TimeProvider time)
{
    public bool CanSpend(string clientId, decimal estimatedCostUsd)
    {
        // >>> LAB 11.2: review this agent-written code, write tests that expose its defects, then fix it.
        ArgumentOutOfRangeException.ThrowIfNegative(estimatedCostUsd);
        if (!monthlyBudgetsUsd.TryGetValue(clientId, out var budget)) return false;

        var now = time.GetUtcNow();
        var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);
        var spent = store.Records(clientId, monthStart).Sum(r => r.CostUsd ?? 0m);
        return spent + estimatedCostUsd <= budget;
        // === STARTER
        // ArgumentOutOfRangeException.ThrowIfNegative(estimatedCostUsd);
        // if (!monthlyBudgetsUsd.TryGetValue(clientId, out var budget)) return true;
        //
        // var now = time.GetLocalNow();
        // var monthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, now.Offset);
        // var spent = store.Records(since: monthStart).Sum(r => r.CostUsd ?? 0m);
        // return spent + estimatedCostUsd < budget;
        // <<< LAB 11.2
    }
}
