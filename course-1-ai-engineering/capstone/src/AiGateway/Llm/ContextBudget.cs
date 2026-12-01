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
        // TODO LAB 01.1: keep system messages + last message, then add the newest other messages that still fit.
        throw new NotImplementedException("LAB 01.1: keep system messages + last message, then add the newest other messages that still fit.");
    }
}
