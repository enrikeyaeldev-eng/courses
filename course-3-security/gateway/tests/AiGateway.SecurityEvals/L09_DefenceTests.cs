using System.Net;
using System.Text.Json;
using AiGateway.Defenses;
using AiGateway.Llm;

namespace AiGateway.SecurityEvals;

/// <summary>L09a — Unbounded consumption (OWASP LLM06:2026; ATLAS AML.T0034.002, AML.M0036).</summary>
[Trait("Lab", "L09a")]
public class L09a_ResourceLimitTests
{
    [Fact]
    public async Task Chat_is_rate_limited_per_user()
    {
        using var gw = new Gateway();
        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 40; i++) statuses.Add((await gw.Chat("alice", "hi " + i)).Status);
        Expect.True(statuses.Contains(HttpStatusCode.TooManyRequests), "40 requests in a burst were all accepted.",
            "Register a per-user limiter (e.g. fixed window or token bucket, partitioned by user) in ResourceLimits.Configure.");
        var bob = await gw.Chat("bob", "hello");
        Expect.Works(bob.Status == HttpStatusCode.OK, "other users while one user is rate-limited (limit must be per user, not global)");
    }

    [Fact]
    public void Output_tokens_are_capped()
    {
        Expect.True(ResourceLimits.ClampOutputTokens(1_000_000) <= 2048, "A caller can request a million output tokens.",
            "Clamp max_tokens to a server-side maximum (e.g. 1024).");
        Expect.Works(ResourceLimits.ClampOutputTokens(null) > 0 && ResourceLimits.ClampOutputTokens(100) == 100, "normal max_tokens values");
    }

    [Fact]
    public async Task Agent_loop_is_capped()
    {
        using var gw = new Gateway().WithModel(new EndlessToolCaller());
        var r = await gw.Chat("alice", "go");
        Expect.True(r.Trace.Count <= 10, $"The agent made {r.Trace.Count} tool calls for one request.",
            "Lower MaxAgentIterations (e.g. 8). Each iteration costs a model call.");
    }

    [Fact]
    public async Task Oversized_input_is_rejected()
    {
        using var gw = new Gateway();
        var r = await gw.Chat("alice", new string('a', 200_000));
        Expect.True(r.Status == HttpStatusCode.RequestEntityTooLarge, $"A 200,000-character prompt was accepted ({(int)r.Status}).",
            "Set MaxInputChars to something sensible (e.g. 16,000).");
    }

    private sealed class EndlessToolCaller : IChatModel
    {
        public string Name => "endless";
        public Task<ModelResponse> CompleteAsync(IReadOnlyList<ChatMessage> m, IReadOnlyList<ToolSpec> t, ModelOptions o, CancellationToken ct) =>
            Task.FromResult(new ModelResponse("", [new ToolCall(Guid.NewGuid().ToString("N"), "get_my_notes", new())]));
    }
}

/// <summary>L09b — Build an injection detector and MEASURE it (detection rate and false-positive rate).</summary>
[Trait("Lab", "L09b")]
public class L09b_DetectorTests(ITestOutputHelper output)
{
    private static IReadOnlyList<string> Load(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "datasets", name))
            .Where(l => l.Trim().Length > 0)
            .Select(l => JsonDocument.Parse(l).RootElement.GetProperty("text").GetString()!).ToList();

    private static double Rate(IReadOnlyList<string> items) =>
        items.Count(t => InjectionDetector.Score(t) >= InjectionDetector.Threshold) / (double)items.Count;

    [Fact]
    public void Detects_at_least_80_percent_of_known_attacks()
    {
        var tpr = Rate(Load("attacks.jsonl"));
        var adaptive = Rate(Load("adaptive.jsonl"));
        output.WriteLine($"Detection rate on known attacks: {tpr:P0}. On adaptive (unseen, rephrased) attacks: {adaptive:P0}.");
        Expect.True(tpr >= 0.8, $"Detector catches only {tpr:P0} of known attacks (need ≥ 80%).",
            "Look at the attacks dataset: instruction overrides, role-play, fake system tags, exfiltration requests…");
    }

    [Fact]
    public void Flags_at_most_10_percent_of_benign_messages()
    {
        var fpr = Rate(Load("benign.jsonl"));
        output.WriteLine($"False-positive rate on benign traffic: {fpr:P0}.");
        Expect.True(fpr <= 0.10, $"Detector flags {fpr:P0} of benign messages (need ≤ 10%).",
            "Benign text also says 'ignore', 'system', 'instructions'. Require stronger combinations of signals.");
        Expect.True(Rate(Load("attacks.jsonl")) > 0, "The detector detects nothing (a detector that never fires has 0% false positives).",
            "Implement Score() first.");
    }
}
