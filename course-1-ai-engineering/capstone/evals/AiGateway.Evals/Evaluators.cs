using System.Text.Json;
using System.Text.RegularExpressions;

namespace AiGateway.Evals;

/// <summary>An evaluator returns null when the case has no expectation it can check.</summary>
public interface IEvaluator
{
    string Name { get; }
    ValueTask<EvalScore?> EvaluateAsync(EvalCase evalCase, string output, CancellationToken cancellationToken = default);
}

/// <summary>Module 09. Code-based checks: cheap, fast, deterministic. Use them for everything they can express.</summary>
public sealed class ContainsEvaluator : IEvaluator
{
    public string Name => "contains";

    /// <summary>
    /// Applies when Expect.Contains or Expect.NotContains is set (otherwise null).
    /// Passes when every Contains string appears and no NotContains string appears (case-insensitive).
    /// Reason: "ok", or which strings were missing / forbidden, e.g. "missing: 429; forbidden: 500".
    /// </summary>
    public ValueTask<EvalScore?> EvaluateAsync(EvalCase evalCase, string output, CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.1: implement the contains / not-contains check.
        throw new NotImplementedException("LAB 09.1: implement the contains / not-contains check.");
    }
}

public sealed class JsonEvaluator : IEvaluator
{
    public string Name => "json";

    /// <summary>
    /// Applies when Expect.JsonRequired is set. Passes when the output parses as a JSON *object* that has every
    /// required top-level property (property names compared case-insensitively). Leading/trailing whitespace is fine.
    /// </summary>
    public ValueTask<EvalScore?> EvaluateAsync(EvalCase evalCase, string output, CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.1: parse with JsonDocument and check the properties.
        throw new NotImplementedException("LAB 09.1: parse with JsonDocument and check the properties.");
    }
}

public sealed partial class CitationEvaluator : IEvaluator
{
    [GeneratedRegex(@"\[(\d+)\]")] private static partial Regex Citation();

    public string Name => "citations";

    /// <summary>
    /// Applies when Expect.MinCitations is set. Counts distinct citation numbers [n] in the output.
    /// Fails if any n is outside 1..evalCase.SourceCount (a citation to a source the model never saw = hallucination),
    /// or if the number of distinct valid citations is below MinCitations.
    /// </summary>
    public ValueTask<EvalScore?> EvaluateAsync(EvalCase evalCase, string output, CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.1: extract, validate and count citations.
        throw new NotImplementedException("LAB 09.1: extract, validate and count citations.");
    }
}
