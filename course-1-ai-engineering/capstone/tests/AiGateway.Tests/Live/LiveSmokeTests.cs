using System.Diagnostics;
using AiGateway.Rag;
using AiGateway.Structured;
using OllamaSharp;

namespace AiGateway.Tests.Live;

/// <summary>
/// Live checks against your local Ollama. NOT used for grading (models are non-deterministic).
/// Run: dotnet run tools/lab.cs -- live    (needs `ollama pull qwen3:1.7b` and `ollama pull all-minilm`)
/// </summary>
[Trait("Category", "Live")]
public class LiveSmokeTests
{
    private static readonly Uri Endpoint = new(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434");
    private static readonly string Model = Environment.GetEnvironmentVariable("CHAT_MODEL") ?? "qwen3:1.7b";

    [Fact]
    public async Task Model_answers_and_reports_usage()
    {
        IChatClient chat = new OllamaApiClient(Endpoint, Model);
        var sw = Stopwatch.StartNew();
        var r = await chat.GetResponseAsync("Reply with the single word: pong", new ChatOptions { Temperature = 0, Reasoning = new() { Effort = ReasoningEffort.None } });
        Console.WriteLine($"{Model}: '{r.Text.Trim()}' in {sw.ElapsedMilliseconds} ms, {r.Usage?.InputTokenCount} in / {r.Usage?.OutputTokenCount} out");
        Assert.Contains("pong", r.Text, StringComparison.OrdinalIgnoreCase);
        Assert.True(r.Usage?.OutputTokenCount > 0);
    }

    [Fact]
    public async Task Structured_triage_works_on_the_real_model()
    {
        IChatClient chat = new OllamaApiClient(Endpoint, Model);
        var system = AiGateway.Prompts.PromptTemplate.Render(AiGateway.Prompts.PromptTemplate.Load("triage.system.md"), new Dictionary<string, string> { ["refund_limit"] = "5,000 MXN" });
        var t = await StructuredExtractor.ExtractAsync<TicketTriage>(chat, system,
            "I was charged twice for November, please refund one charge.", TicketTriage.Validate);
        Assert.Equal(TicketCategory.Billing, t.Category);
    }

    [Fact]
    public async Task Embeddings_put_related_texts_closer()
    {
        IEmbeddingGenerator<string, Embedding<float>> emb = new OllamaApiClient(Endpoint, Environment.GetEnvironmentVariable("EMBED_MODEL") ?? "all-minilm");
        var v = await emb.GenerateAsync(["rate limit exceeded, HTTP 429", "too many requests per minute", "chocolate cake recipe"]);
        var related = InMemoryVectorIndex.CosineSimilarity(v[0].Vector.Span, v[1].Vector.Span);
        var unrelated = InMemoryVectorIndex.CosineSimilarity(v[0].Vector.Span, v[2].Vector.Span);
        Console.WriteLine($"related {related:F3} vs unrelated {unrelated:F3}");
        Assert.True(related > unrelated);
    }
}
