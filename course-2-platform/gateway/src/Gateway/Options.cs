namespace Gateway;

/// <summary>Top-level gateway settings. Bound from the "Gateway" section (env: Gateway__*).</summary>
public sealed class GatewayOptions
{
    /// <summary>"mock" (default, deterministic, free) or "ollama".</summary>
    public string Provider { get; set; } = "mock";

    /// <summary>Model used when a request does not name one.</summary>
    public string DefaultModel { get; set; } = "mock-small";

    /// <summary>If set, every /v1/* request must send "Authorization: Bearer {ApiKey}".</summary>
    public string? ApiKey { get; set; }

    /// <summary>How long in-flight requests may run after SIGTERM before the process exits.</summary>
    public int ShutdownTimeoutSeconds { get; set; } = 30;
}

/// <summary>Settings for the deterministic mock model (env: Mock__*).</summary>
public sealed class MockOptions
{
    /// <summary>Delay before the first token (simulates model latency).</summary>
    public int LatencyMs { get; set; } = 150;

    /// <summary>Delay between streamed tokens.</summary>
    public int StreamDelayMs { get; set; } = 40;
}

/// <summary>Settings for a real local model served by Ollama (env: Ollama__*).</summary>
public sealed class OllamaOptions
{
    public string? BaseUrl { get; set; }
    public string ChatModel { get; set; } = "qwen2.5:0.5b";
    public int TimeoutSeconds { get; set; } = 300;
}

/// <summary>Qdrant vector store settings (env: VectorStore__*). Disabled when Url is empty.</summary>
public sealed class VectorStoreOptions
{
    public string? Url { get; set; }
    public string Collection { get; set; } = "docs";
    public int Dimensions { get; set; } = 64;
}

/// <summary>Fault injection used by the course's break-fix labs (env: Chaos__*).</summary>
public sealed class ChaosOptions
{
    /// <summary>Wait this long before starting to listen (simulates loading a model).</summary>
    public int StartupDelaySeconds { get; set; }

    /// <summary>Make /readyz always return 503.</summary>
    public bool FailReadiness { get; set; }

    /// <summary>Allocate this many MB at startup and keep it (to demonstrate OOMKilled).</summary>
    public int AllocateMb { get; set; }
}

/// <summary>Price per one million tokens, in USD, for a model.</summary>
public sealed class ModelPrice
{
    public double InputPer1M { get; set; }
    public double OutputPer1M { get; set; }
}
