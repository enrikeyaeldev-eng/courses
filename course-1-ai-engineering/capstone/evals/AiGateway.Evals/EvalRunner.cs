namespace AiGateway.Evals;

/// <summary>Module 09. Runs a dataset through the system under test and scores every output.</summary>
public static class EvalRunner
{
    /// <summary>
    /// For each case, in order:
    ///  1. output = await system(case). If it throws, the case fails with Error = exception message, Output "", no scores,
    ///     and the run continues (one broken case must not hide the others).
    ///  2. Run every evaluator; ignore null scores (not applicable).
    ///  3. The case passes when there was no error AND every score passed. A case with zero applicable scores fails
    ///     (an eval that checks nothing is a bug in the dataset).
    /// PassRate = passed cases / total cases (0 when there are no cases).
    /// </summary>
    public static async Task<EvalReport> RunAsync(
        IReadOnlyList<EvalCase> cases,
        Func<EvalCase, CancellationToken, Task<string>> system,
        IReadOnlyList<IEvaluator> evaluators,
        CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.3: run, score, aggregate.
        throw new NotImplementedException("LAB 09.3: run, score, aggregate.");
    }
}
