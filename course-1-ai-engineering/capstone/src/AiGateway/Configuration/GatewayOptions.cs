namespace AiGateway.Configuration;

/// <summary>
/// All gateway settings. Bound from the "Gateway" configuration section, so every value can be set
/// with an environment variable using double underscores, e.g. <c>Gateway__Providers__local__Model=qwen3:8b</c>.
/// Secrets (API keys) must come from environment variables or a secret store, never from appsettings.json.
/// </summary>
public sealed class GatewayOptions
{
    public const string Section = "Gateway";

    /// <summary>Named provider deployments, e.g. "local" → Ollama qwen3:1.7b.</summary>
    public Dictionary<string, ProviderOptions> Providers { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Model aliases → ordered list of provider names (first = preferred, rest = fallbacks).</summary>
    public Dictionary<string, List<string>> Routes { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Provider used for embeddings (RAG).</summary>
    public string EmbeddingProvider { get; set; } = "local-embeddings";

    /// <summary>
    /// Prices per model id, in USD per million tokens. A list, not a dictionary, because model ids such as
    /// "qwen3:1.7b" contain ':' — the configuration system's path separator — and would be split into nested keys.
    /// </summary>
    public List<ModelPriceEntry> Prices { get; set; } = [];

    /// <summary>Clients allowed to call the gateway.</summary>
    public List<ClientOptions> Clients { get; set; } = [];

    public CacheOptions Cache { get; set; } = new();
    public TelemetryOptions Telemetry { get; set; } = new();
    public RagOptions Rag { get; set; } = new();
    public SecurityOptions Security { get; set; } = new();

    /// <summary>Optional external MCP server whose tools the gateway can use (Module 05).</summary>
    public string? McpServerUrl { get; set; }
}

public sealed record ModelPriceEntry : Llm.ModelPrice
{
    public string Model { get; init; } = "";
}

public sealed class ProviderOptions
{
    /// <summary>"ollama", "openai" (any OpenAI-compatible API) or "bedrock".</summary>
    public string Type { get; set; } = "ollama";
    public string? Endpoint { get; set; }
    public string Model { get; set; } = "";
    /// <summary>Secret. Set via environment variable only.</summary>
    public string? ApiKey { get; set; }
    /// <summary>AWS region for Bedrock.</summary>
    public string? Region { get; set; }
    /// <summary>Ollama only: let thinking models reason by default. False = the gateway asks for no reasoning (faster, fewer tokens).</summary>
    public bool Thinking { get; set; }
}

public sealed class ClientOptions
{
    public string Id { get; set; } = "";
    /// <summary>Secret. Set via environment variable only.</summary>
    public string ApiKey { get; set; } = "";
    public int RequestsPerMinute { get; set; } = 60;
    public List<string> AllowedTools { get; set; } = [];
    /// <summary>Monthly spending limit in USD (Module 11). Local models cost 0, so the default never blocks them.</summary>
    public decimal MonthlyBudgetUsd { get; set; } = 10m;
}

public sealed class CacheOptions
{
    public bool Enabled { get; set; } = true;
    public int TtlSeconds { get; set; } = 300;
}

public sealed class TelemetryOptions
{
    /// <summary>Record prompt and response text in traces. Off by default: prompts often contain personal data.</summary>
    public bool LogContent { get; set; }
    /// <summary>OTLP endpoint, e.g. http://localhost:4317. Usually set with OTEL_EXPORTER_OTLP_ENDPOINT instead.</summary>
    public string? OtlpEndpoint { get; set; }
}

public sealed class RagOptions
{
    public string HandbookPath { get; set; } = "data/handbook";
    public int TopK { get; set; } = 4;
    public float MinScore { get; set; } = 0.2f;
    public int ChunkMaxChars { get; set; } = 800;
    public int ChunkOverlapChars { get; set; } = 100;
}

public sealed class SecurityOptions
{
    public bool RedactPii { get; set; } = true;
    public bool BlockSuspectedInjection { get; set; } = true;
}
