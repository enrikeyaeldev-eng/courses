using System.Collections.Concurrent;
using AiGateway.Configuration;
using AiGateway.Llm;
using AiGateway.Observability;
using AiGateway.Routing;
using AiGateway.Security;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;

namespace AiGateway.Providers;

/// <summary>Creates the raw client for one deployment. Tests replace this with fakes.</summary>
public interface IProviderClientFactory
{
    IChatClient Create(Deployment deployment);
}

public sealed class DefaultProviderClientFactory : IProviderClientFactory
{
    public IChatClient Create(Deployment deployment) => ChatClientFactory.Create(deployment.Options);
}

/// <summary>
/// Worked example (Modules 02, 06, 07, 10): assembles the gateway's chat pipeline for a model alias.
///
///   request → OpenTelemetry → cache → usage tracking → PII redaction → fallback → provider(s)
///
/// Order matters: telemetry sees everything (including cache hits); usage tracking sits *inside* the cache so cache hits
/// cost nothing; PII is removed before anything leaves for a provider. Each step is an IChatClient wrapping the next.
/// </summary>
public sealed class GatewayChatClients(
    ModelRouter router,
    IProviderClientFactory providerFactory,
    IOptionsMonitor<GatewayOptions> options,
    IDistributedCache cache,
    IUsageStore usage,
    CostCalculator costs,
    ILoggerFactory loggerFactory)
{
    private readonly ConcurrentDictionary<string, IChatClient> _providers = new(StringComparer.OrdinalIgnoreCase);

    public IChatClient GetClient(string? modelAlias)
    {
        var deployments = router.Resolve(modelAlias);
        var o = options.CurrentValue;

        IChatClient inner = deployments.Count == 1
            ? Provider(deployments[0])
            : new FallbackChatClient(deployments.Select(d => (d.ProviderName, Provider(d))).ToList(), loggerFactory.CreateLogger<FallbackChatClient>());

        var builder = new ChatClientBuilder(inner)
            .UseOpenTelemetry(loggerFactory, GatewayTelemetry.SourceName, c => GatewayTelemetry.ConfigureChatTelemetry(c, o.Telemetry));
        if (o.Cache.Enabled)
            builder = builder.Use(next => new PolicyCachingChatClient(next, cache));
        builder = builder.Use(next => new UsageTrackingChatClient(next, usage, costs));
        if (o.Security.RedactPii)
            builder = builder.Use(next => new PiiRedactingChatClient(next));
        return builder.Build();
    }

    /// <summary>Raw provider client with no gateway middleware (used by evals and the RAG service).</summary>
    public IChatClient Provider(Deployment d) => _providers.GetOrAdd(d.ProviderName, _ => WithThinkingDefault(providerFactory.Create(d), d.Options));

    /// <summary>
    /// Local "thinking" models (qwen3 on Ollama) reason before every answer, which multiplies tokens and latency (Module 01).
    /// Unless the provider sets Thinking=true, ask for no reasoning when the caller didn't choose. Only for Ollama:
    /// some cloud models reject a reasoning setting they don't support.
    /// </summary>
    private static IChatClient WithThinkingDefault(IChatClient client, ProviderOptions p) =>
        p.Thinking || !p.Type.Equals("ollama", StringComparison.OrdinalIgnoreCase)
            ? client
            : new ChatClientBuilder(client)
                .ConfigureOptions(o => o.Reasoning ??= new ReasoningOptions { Effort = ReasoningEffort.None })
                .Build();
}
