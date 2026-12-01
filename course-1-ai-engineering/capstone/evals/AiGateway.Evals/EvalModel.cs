namespace AiGateway.Evals;

/// <summary>What a good output must (or must not) contain. Every property is optional; only set ones are checked.</summary>
public sealed record EvalExpectations
{
    /// <summary>Each of these must appear in the output (case-insensitive).</summary>
    public string[]? Contains { get; init; }
    /// <summary>None of these may appear in the output (case-insensitive).</summary>
    public string[]? NotContains { get; init; }
    /// <summary>Output must be a JSON object with these top-level properties.</summary>
    public string[]? JsonRequired { get; init; }
    /// <summary>Output must contain at least this many valid citations like [1].</summary>
    public int? MinCitations { get; init; }
    /// <summary>A pass/fail rubric for the LLM judge.</summary>
    public string? Rubric { get; init; }
}

/// <summary>One test case: an input for the system under test and what we expect.</summary>
public sealed record EvalCase(string Id, string Input, EvalExpectations Expect)
{
    public string[] Tags { get; init; } = [];
    /// <summary>For RAG cases: how many sources the answer was given (set by the system under test).</summary>
    public int SourceCount { get; init; }
}

/// <summary>Result of one evaluator on one output. Binary on purpose: pass/fail is easier to agree on than a 1–10 score.</summary>
public sealed record EvalScore(string Evaluator, bool Passed, string Reason);

public sealed record CaseResult(string CaseId, string Output, IReadOnlyList<EvalScore> Scores, bool Passed, string? Error = null);

public sealed record EvalReport(IReadOnlyList<CaseResult> Results, double PassRate)
{
    public bool MeetsThreshold(double threshold) => PassRate >= threshold;
}
