using Microsoft.Extensions.AI;

namespace AiGateway.Llm;

/// <summary>Price of a model in USD per one million tokens.</summary>
public record ModelPrice
{
    public decimal InputPerMillion { get; init; }
    public decimal OutputPerMillion { get; init; }
    /// <summary>Some providers charge less for input tokens served from their prompt cache. Null = same as input.</summary>
    public decimal? CachedInputPerMillion { get; init; }
}

/// <summary>Module 01. Turns token usage into money.</summary>
public sealed class CostCalculator(IReadOnlyDictionary<string, ModelPrice> prices)
{
    /// <summary>
    /// Cost in USD of one request, rounded to 6 decimal places, or <c>null</c> if the model has no price.
    /// - Cached input tokens (<see cref="UsageDetails.CachedInputTokenCount"/>) are a subset of the input tokens
    ///   and are billed at <see cref="ModelPrice.CachedInputPerMillion"/> (or the normal input price if that is null).
    /// - The rest of the input tokens are billed at <see cref="ModelPrice.InputPerMillion"/>.
    /// - Output tokens are billed at <see cref="ModelPrice.OutputPerMillion"/>. (Reasoning/"thinking" tokens are
    ///   already included in OutputTokenCount, and you pay for them.)
    /// - Missing counts are treated as 0.
    /// </summary>
    public decimal? Calculate(string? modelId, UsageDetails? usage)
    {
        // TODO LAB 01.2: look up the price (case-insensitive) and apply the three rates.
        throw new NotImplementedException("LAB 01.2: look up the price (case-insensitive) and apply the three rates.");
    }
}
