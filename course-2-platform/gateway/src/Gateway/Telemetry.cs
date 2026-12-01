using System.Diagnostics;
using System.Diagnostics.Metrics;
using Microsoft.Extensions.Options;

namespace Gateway;

/// <summary>
/// Custom traces and metrics. Names follow the OpenTelemetry GenAI semantic conventions,
/// which are still "Development" status (Dec 2026) — names may change in future releases.
/// https://opentelemetry.io/docs/specs/semconv/gen-ai/
/// </summary>
public sealed class GatewayTelemetry : IDisposable
{
    public const string SourceName = "Gateway";

    public ActivitySource Source { get; } = new(SourceName);
    private readonly Meter _meter = new(SourceName);
    private readonly Histogram<long> _tokens;
    private readonly Histogram<double> _duration;
    private readonly Counter<double> _cost;
    private readonly Counter<long> _tokenCount;
    private readonly Counter<long> _requests;
    private readonly IOptionsMonitor<Dictionary<string, ModelPrice>> _prices;

    public GatewayTelemetry(IOptionsMonitor<Dictionary<string, ModelPrice>> prices)
    {
        _prices = prices;
        _tokens = _meter.CreateHistogram<long>("gen_ai.client.token.usage", "{token}",
            "Tokens used per model call, split by gen_ai.token.type (input/output).",
            advice: new InstrumentAdvice<long> { HistogramBucketBoundaries = [1, 4, 16, 64, 256, 1024, 4096, 16384, 65536] });
        _duration = _meter.CreateHistogram<double>("gen_ai.client.operation.duration", "s",
            "Duration of model calls in seconds.",
            advice: new InstrumentAdvice<double> { HistogramBucketBoundaries = [0.05, 0.1, 0.25, 0.5, 1, 2.5, 5, 10, 30, 60, 120] });
        // Same names and units as the Course 1 gateway, so dashboards and alerts work with either.
        _cost = _meter.CreateCounter<double>("gateway.cost", "USD",
            "Estimated model cost in US dollars, from the configured price table.");
        _tokenCount = _meter.CreateCounter<long>("gateway.tokens", "{token}",
            "Tokens processed by the gateway, by gen_ai.token.type.");
        _requests = _meter.CreateCounter<long>("gateway.llm.requests", "{request}",
            "Model calls, by outcome.");
    }

    public Activity? StartChat(string provider, string model) =>
        Source.StartActivity($"chat {model}", ActivityKind.Client)?
            .SetTag("gen_ai.operation.name", "chat")
            .SetTag("gen_ai.provider.name", provider)
            .SetTag("gen_ai.request.model", model);

    public void Record(Activity? activity, string provider, string model, Usage usage, double seconds, string outcome)
    {
        var tags = new TagList
        {
            { "gen_ai.operation.name", "chat" },
            { "gen_ai.provider.name", provider },
            { "gen_ai.request.model", model }
        };
        _duration.Record(seconds, tags);
        _requests.Add(1, new TagList { { "gen_ai.request.model", model }, { "outcome", outcome } });
        if (outcome != "ok") return;

        var input = tags; input.Add("gen_ai.token.type", "input");
        var output = tags; output.Add("gen_ai.token.type", "output");
        _tokens.Record(usage.PromptTokens, input);
        _tokens.Record(usage.CompletionTokens, output);
        _tokenCount.Add(usage.PromptTokens, input);
        _tokenCount.Add(usage.CompletionTokens, output);

        var cost = EstimateCost(model, usage);
        if (cost > 0) _cost.Add(cost, new TagList { { "gen_ai.request.model", model } });

        activity?.SetTag("gen_ai.usage.input_tokens", usage.PromptTokens);
        activity?.SetTag("gen_ai.usage.output_tokens", usage.CompletionTokens);
        activity?.SetTag("gateway.cost_usd", cost);
    }

    public double EstimateCost(string model, Usage usage)
    {
        var table = _prices.CurrentValue;
        if (!table.TryGetValue(model, out var price) && !table.TryGetValue("default", out price)) return 0;
        return usage.PromptTokens / 1_000_000.0 * price.InputPer1M + usage.CompletionTokens / 1_000_000.0 * price.OutputPer1M;
    }

    public void Dispose()
    {
        Source.Dispose();
        _meter.Dispose();
    }
}
