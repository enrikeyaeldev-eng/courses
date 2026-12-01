using AiGateway.Llm;

namespace AiGateway.Tests.Lab01;

[Trait("Lab", "01"), Trait("Step", "01.2")]
public class CostCalculatorTests
{
    private static readonly CostCalculator Calc = new(new Dictionary<string, ModelPrice>
    {
        ["big-model"] = new() { InputPerMillion = 3m, OutputPerMillion = 15m, CachedInputPerMillion = 0.30m },
        ["small-model"] = new() { InputPerMillion = 0.10m, OutputPerMillion = 0.40m },
        ["local"] = new() { InputPerMillion = 0m, OutputPerMillion = 0m },
    });

    [Fact]
    public void Prices_input_and_output_separately() =>
        // 1,000 in × $3/M + 500 out × $15/M = 0.003 + 0.0075
        Assert.Equal(0.0105m, Calc.Calculate("big-model", new UsageDetails { InputTokenCount = 1000, OutputTokenCount = 500 }));

    [Fact]
    public void Cached_input_tokens_use_the_cached_price() =>
        // 1,000 input of which 800 cached: 200×3 + 800×0.30 = 600 + 240 = 840 → $0.00084; no output
        Assert.Equal(0.00084m, Calc.Calculate("big-model", new UsageDetails { InputTokenCount = 1000, CachedInputTokenCount = 800 }));

    [Fact]
    public void Cached_tokens_without_a_cached_price_use_the_input_price() =>
        Assert.Equal(0.0001m, Calc.Calculate("small-model", new UsageDetails { InputTokenCount = 1000, CachedInputTokenCount = 1000 }));

    [Fact]
    public void Model_lookup_is_case_insensitive() =>
        Assert.Equal(0.0004m, Calc.Calculate("SMALL-MODEL", new UsageDetails { OutputTokenCount = 1000 }));

    [Fact]
    public void Unknown_model_or_missing_usage_returns_null()
    {
        Assert.Null(Calc.Calculate("mystery", new UsageDetails { InputTokenCount = 1 }));
        Assert.Null(Calc.Calculate("big-model", null));
        Assert.Null(Calc.Calculate(null, new UsageDetails()));
    }

    [Fact]
    public void Free_local_models_cost_zero_not_null() =>
        Assert.Equal(0m, Calc.Calculate("local", new UsageDetails { InputTokenCount = 5000, OutputTokenCount = 5000 }));

    [Fact]
    public void Rounds_to_six_decimals() =>
        // 1 token × $3/M = 0.000003
        Assert.Equal(0.000003m, Calc.Calculate("big-model", new UsageDetails { InputTokenCount = 1 }));
}
