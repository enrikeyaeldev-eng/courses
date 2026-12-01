using Microsoft.Extensions.AI;

namespace AiGateway.Llm;

/// <summary>Counts tokens in a piece of text. Real tokenizers differ per model family.</summary>
public interface ITokenCounter
{
    int Count(string text);
}

/// <summary>
/// Cheap estimate: about 4 characters per token for English text (fewer for Spanish, code or emoji).
/// Good enough for budgeting. Use the model's own tokenizer (e.g. Microsoft.ML.Tokenizers) when you need exact numbers.
/// </summary>
public sealed class ApproximateTokenCounter : ITokenCounter
{
    public int Count(string text) => string.IsNullOrEmpty(text) ? 0 : (text.Length + 3) / 4;
}

public sealed class ContextBudgetExceededException(string message) : Exception(message);
