using Microsoft.Extensions.AI;

namespace AiGateway.Llm;

/// <summary>
/// Module 01. Keeps a conversation inside the model's context window by dropping the oldest turns.
/// </summary>
public static class ContextBudget
{
    /// <summary>Every message costs a few tokens of formatting (role markers etc.) on top of its text.</summary>
    public const int PerMessageOverhead = 4;

    public static int CountMessage(ChatMessage message, ITokenCounter counter) =>
        PerMessageOverhead + counter.Count(message.Text ?? string.Empty);

    /// <summary>
    /// Returns the messages that fit in <paramref name="maxTokens"/>, in their original order.
    /// Rules:
    ///  1. Every system message is always kept.
    ///  2. The last message (the user's current turn) is always kept.
    ///  3. Then keep as many of the remaining messages as fit, newest first.
    ///  4. If rules 1 and 2 alone do not fit, throw <see cref="ContextBudgetExceededException"/>.
    /// </summary>
    public static IList<ChatMessage> Fit(IReadOnlyList<ChatMessage> messages, int maxTokens, ITokenCounter counter)
    {
        // >>> LAB 01.1: keep system messages + last message, then add the newest other messages that still fit.
        if (messages.Count == 0) return [];

        var keep = new bool[messages.Count];
        var used = 0;
        var last = messages.Count - 1;
        for (var i = 0; i < messages.Count; i++)
        {
            if (messages[i].Role == ChatRole.System || i == last)
            {
                keep[i] = true;
                used += CountMessage(messages[i], counter);
            }
        }

        if (used > maxTokens)
            throw new ContextBudgetExceededException(
                $"System prompt and current message need {used} tokens but the budget is {maxTokens}.");

        for (var i = last - 1; i >= 0; i--)
        {
            if (keep[i]) continue;
            var cost = CountMessage(messages[i], counter);
            if (used + cost > maxTokens) break; // stop at the first gap so the kept history stays contiguous
            keep[i] = true;
            used += cost;
        }

        var result = new List<ChatMessage>();
        for (var i = 0; i < messages.Count; i++)
            if (keep[i]) result.Add(messages[i]);
        return result;
        // <<< LAB 01.1
    }
}
