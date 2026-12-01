using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AiGateway.Agents;

public sealed record BriefingResult(string Plan, string Draft, bool Approved, int Rounds, IReadOnlyList<string> Feedback);

/// <summary>
/// Extension E1. A multi-step workflow built from three Microsoft Agent Framework agents:
///   planner → writer → reviewer, looping writer ⇄ reviewer until approved (the "evaluator-optimizer" pattern).
/// It is a *workflow* (our code decides the steps), not a free-roaming agent: predictable, testable, bounded.
/// </summary>
public sealed class BriefingWorkflow(IChatClient chatClient, int maxRounds = 3)
{
    public const string PlannerInstructions = "You are a planner. Given a topic, reply with a numbered outline of 3 to 5 points. Outline only.";
    public const string WriterInstructions = "You are a technical writer. Write a short briefing (under 200 words) that follows the outline. If reviewer feedback is given, revise the draft to address it.";
    public const string ReviewerInstructions = "You are a strict reviewer. If the briefing is accurate, follows the outline and is under 200 words, reply with exactly APPROVED. Otherwise reply with specific feedback in at most 3 bullet points.";

    /// <summary>
    /// 1. Create three agents with <c>chatClient.AsAIAgent(instructions: ..., name: ...)</c>, names "planner", "writer", "reviewer".
    /// 2. plan = planner.RunAsync($"Topic: {topic}").Text
    /// 3. Round r = 1..maxRounds:
    ///      draft = writer.RunAsync(prompt).Text, where prompt is "Outline:\n{plan}" for round 1 and
    ///              "Outline:\n{plan}\n\nPrevious draft:\n{draft}\n\nReviewer feedback:\n{feedback}" afterwards.
    ///      review = reviewer.RunAsync($"Outline:\n{plan}\n\nBriefing:\n{draft}").Text
    ///      If review (trimmed) starts with "APPROVED" (case-insensitive) → return Approved = true, Rounds = r.
    ///      Otherwise add review to Feedback and continue.
    /// 4. After maxRounds without approval → return the last draft with Approved = false, Rounds = maxRounds.
    /// </summary>
    public async Task<BriefingResult> RunAsync(string topic, CancellationToken cancellationToken = default)
    {
        // >>> LAB E1: build the agents and run the bounded loop.
        AIAgent planner = chatClient.AsAIAgent(instructions: PlannerInstructions, name: "planner");
        AIAgent writer = chatClient.AsAIAgent(instructions: WriterInstructions, name: "writer");
        AIAgent reviewer = chatClient.AsAIAgent(instructions: ReviewerInstructions, name: "reviewer");

        var plan = (await planner.RunAsync($"Topic: {topic}", cancellationToken: cancellationToken)).Text;
        var feedback = new List<string>();
        var draft = "";

        for (var round = 1; round <= maxRounds; round++)
        {
            var prompt = round == 1
                ? $"Outline:\n{plan}"
                : $"Outline:\n{plan}\n\nPrevious draft:\n{draft}\n\nReviewer feedback:\n{feedback[^1]}";
            draft = (await writer.RunAsync(prompt, cancellationToken: cancellationToken)).Text;

            var review = (await reviewer.RunAsync($"Outline:\n{plan}\n\nBriefing:\n{draft}", cancellationToken: cancellationToken)).Text;
            if (review.Trim().StartsWith("APPROVED", StringComparison.OrdinalIgnoreCase))
                return new BriefingResult(plan, draft, true, round, feedback);
            feedback.Add(review);
        }

        return new BriefingResult(plan, draft, false, maxRounds, feedback);
        // <<< LAB E1
    }
}
