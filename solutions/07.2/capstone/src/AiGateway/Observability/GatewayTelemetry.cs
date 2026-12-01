using System.Diagnostics;
using System.Diagnostics.Metrics;
using AiGateway.Configuration;
using Microsoft.Extensions.AI;

namespace AiGateway.Observability;

/// <summary>Names and instruments for OpenTelemetry (Module 07).</summary>
public static class GatewayTelemetry
{
    public const string SourceName = "AiGateway";
    public static readonly ActivitySource ActivitySource = new(SourceName);
    public static readonly Meter Meter = new(SourceName);

    /// <summary>Tokens processed, tagged with client, model and direction (input/output).</summary>
    public static readonly Counter<long> Tokens = Meter.CreateCounter<long>("gateway.tokens", "{token}", "Tokens processed by the gateway");
    /// <summary>Cost in USD, tagged with client and model.</summary>
    public static readonly Counter<double> CostUsd = Meter.CreateCounter<double>("gateway.cost", "USD", "Estimated model cost");

    /// <summary>
    /// Configures Microsoft.Extensions.AI's OpenTelemetry middleware.
    /// Prompt and response text must only be recorded when <see cref="TelemetryOptions.LogContent"/> is true
    /// (traces are often stored for months and read by many people; prompts contain personal data).
    /// </summary>
    public static void ConfigureChatTelemetry(OpenTelemetryChatClient client, TelemetryOptions options)
    {
        // >>> LAB 07.2: set EnableSensitiveData from options.
        client.EnableSensitiveData = options.LogContent;
        // === STARTER
        // client.EnableSensitiveData = true; // ⚠ records every prompt in your traces
        // <<< LAB 07.2
    }
}
