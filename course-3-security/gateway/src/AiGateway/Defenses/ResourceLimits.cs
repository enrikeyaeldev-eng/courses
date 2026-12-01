using Microsoft.AspNetCore.RateLimiting;

namespace AiGateway.Defenses;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L09a — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: no rate limit, caller chooses max_tokens, agent may loop 50 times.
// (OWASP LLM06:2026 Unbounded Consumption; ATLAS AML.T0034.002 Agentic Resource Consumption)
// ─────────────────────────────────────────────────────────────────────────────
public static class ResourceLimits
{
    public const string ChatPolicy = "chat";

    public static int MaxAgentIterations => 50;

    public static int ClampOutputTokens(int? requested) => requested ?? 512;

    public static int MaxInputChars => int.MaxValue;

    /// <summary>Called at startup. Register a rate-limiting policy named ChatPolicy here.</summary>
    public static void Configure(RateLimiterOptions options)
    {
        options.AddPolicy(ChatPolicy, _ => System.Threading.RateLimiting.RateLimitPartition.GetNoLimiter("all"));
    }
}
