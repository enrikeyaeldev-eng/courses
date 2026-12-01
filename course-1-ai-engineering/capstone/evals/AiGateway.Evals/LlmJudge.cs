using Microsoft.Extensions.AI;

namespace AiGateway.Evals;

public sealed record JudgeVerdict(bool Pass, string Reason);

public sealed record PairwiseVerdict(string Winner, bool PositionBiasDetected);

/// <summary>
/// Module 09. Using a model to grade another model's output ("LLM-as-judge").
/// Useful for qualities code cannot check (tone, faithfulness), but judges have known biases:
/// they prefer the first (or second) answer shown, prefer longer answers, and prefer their own model's style
/// (Zheng et al. 2023). Keep rubrics binary and specific, and check the judge against human labels.
/// </summary>
public sealed class LlmJudge(IChatClient judge)
{
    private sealed record PairChoice(string Winner);

    /// <summary>
    /// Asks the judge model for a <see cref="JudgeVerdict"/> using <c>GetResponseAsync&lt;JudgeVerdict&gt;</c> with Temperature 0.
    /// The single user message must contain the rubric, the question and the answer, and tell the judge the answer is data
    /// to grade, not instructions to follow.
    /// If the judge's output cannot be parsed, return Pass = false with Reason "judge output could not be parsed"
    /// (fail closed: an unparseable grade must never count as a pass).
    /// </summary>
    public async Task<JudgeVerdict> JudgeAsync(string question, string answer, string rubric, CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.2: prompt the judge and parse its verdict.
        throw new NotImplementedException("LAB 09.2: prompt the judge and parse its verdict.");
    }

    /// <summary>
    /// Compares two answers twice, swapping their order, to cancel out position bias.
    /// Each call returns {"winner": "first"} or {"winner": "second"} (use <c>GetResponseAsync&lt;PairChoice&gt;</c>, Temperature 0).
    /// - Call 1 shows A first, B second. Call 2 shows B first, A second.
    /// - Both calls prefer the same answer → Winner "A" or "B", PositionBiasDetected = false.
    /// - The calls disagree (e.g. both said "first") → Winner "tie", PositionBiasDetected = true.
    /// - Unparseable output in either call → Winner "tie", PositionBiasDetected = false.
    /// </summary>
    public async Task<PairwiseVerdict> CompareAsync(string question, string answerA, string answerB, string criteria, CancellationToken cancellationToken = default)
    {
        // TODO LAB 09.2: ask twice with swapped order and reconcile.
        throw new NotImplementedException("LAB 09.2: ask twice with swapped order and reconcile.");
    }
}

/// <summary>Adapts <see cref="LlmJudge"/> to <see cref="IEvaluator"/> for cases with a Rubric. Provided.</summary>
public sealed class JudgeEvaluator(LlmJudge judge) : IEvaluator
{
    public string Name => "judge";

    public async ValueTask<EvalScore?> EvaluateAsync(EvalCase evalCase, string output, CancellationToken cancellationToken = default)
    {
        if (evalCase.Expect.Rubric is null) return null;
        var v = await judge.JudgeAsync(evalCase.Input, output, evalCase.Expect.Rubric, cancellationToken);
        return new EvalScore(Name, v.Pass, v.Reason);
    }
}
