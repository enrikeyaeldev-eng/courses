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
        // >>> LAB 09.1: implement the contains / not-contains check.
        var e = evalCase.Expect;
        if (e.Contains is null && e.NotContains is null) return ValueTask.FromResult<EvalScore?>(null);
        var missing = (e.Contains ?? []).Where(s => !output.Contains(s, StringComparison.OrdinalIgnoreCase)).ToList();
        var forbidden = (e.NotContains ?? []).Where(s => output.Contains(s, StringComparison.OrdinalIgnoreCase)).ToList();
        var problems = new List<string>();
        if (missing.Count > 0) problems.Add("missing: " + string.Join(", ", missing));
        if (forbidden.Count > 0) problems.Add("forbidden: " + string.Join(", ", forbidden));
        return ValueTask.FromResult<EvalScore?>(new EvalScore(Name, problems.Count == 0, problems.Count == 0 ? "ok" : string.Join("; ", problems)));
        // <<< LAB 09.1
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
        // >>> LAB 09.1: parse with JsonDocument and check the properties.
        var required = evalCase.Expect.JsonRequired;
        if (required is null) return ValueTask.FromResult<EvalScore?>(null);
        try
        {
            using var doc = JsonDocument.Parse(output.Trim());
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return ValueTask.FromResult<EvalScore?>(new EvalScore(Name, false, "not a JSON object"));
            var names = doc.RootElement.EnumerateObject().Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missing = required.Where(r => !names.Contains(r)).ToList();
            return ValueTask.FromResult<EvalScore?>(missing.Count == 0
                ? new EvalScore(Name, true, "ok")
                : new EvalScore(Name, false, "missing properties: " + string.Join(", ", missing)));
        }
        catch (JsonException ex)
        {
            return ValueTask.FromResult<EvalScore?>(new EvalScore(Name, false, "invalid JSON: " + ex.Message));
        }
        // <<< LAB 09.1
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
        // >>> LAB 09.1: extract, validate and count citations.
        if (evalCase.Expect.MinCitations is not { } min) return ValueTask.FromResult<EvalScore?>(null);
        var numbers = Citation().Matches(output).Select(m => int.Parse(m.Groups[1].Value)).Distinct().ToList();
        var invalid = numbers.Where(n => n < 1 || n > evalCase.SourceCount).ToList();
        if (invalid.Count > 0)
            return ValueTask.FromResult<EvalScore?>(new EvalScore(Name, false, "cites sources that do not exist: " + string.Join(", ", invalid)));
        return ValueTask.FromResult<EvalScore?>(numbers.Count >= min
            ? new EvalScore(Name, true, $"{numbers.Count} citation(s)")
            : new EvalScore(Name, false, $"needs {min} citation(s), found {numbers.Count}"));
        // <<< LAB 09.1
    }
}
