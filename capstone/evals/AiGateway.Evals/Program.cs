using System.Diagnostics;
using System.Text.Json;
using AiGateway.Evals;
using AiGateway.Prompts;
using AiGateway.Rag;
using AiGateway.Structured;
using Microsoft.Extensions.AI;
using OllamaSharp;

// Live eval runner (Module 09). Talks to your local Ollama — free, but slow on a laptop (a few minutes).
//   dotnet run --project evals/AiGateway.Evals -- [triage|rag|all] [--threshold 0.7]
// Environment variables: OLLAMA_ENDPOINT (default http://localhost:11434), CHAT_MODEL (qwen3:1.7b),
// EMBED_MODEL (all-minilm), JUDGE_MODEL (defaults to CHAT_MODEL; a judge from another model family is better).

var suite = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "all";
var thresholdArg = Array.IndexOf(args, "--threshold");
var threshold = thresholdArg >= 0 ? double.Parse(args[thresholdArg + 1], System.Globalization.CultureInfo.InvariantCulture) : 0.7;

var endpoint = new Uri(Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434");
var chatModel = Environment.GetEnvironmentVariable("CHAT_MODEL") ?? "qwen3:1.7b";
var embedModel = Environment.GetEnvironmentVariable("EMBED_MODEL") ?? "all-minilm";
var judgeModel = Environment.GetEnvironmentVariable("JUDGE_MODEL") ?? chatModel;

IChatClient chat = new OllamaApiClient(endpoint, chatModel);
IChatClient judgeClient = new OllamaApiClient(endpoint, judgeModel);
IEmbeddingGenerator<string, Embedding<float>> embeddings = new OllamaApiClient(endpoint, embedModel);
var evaluators = new IEvaluator[] { new ContainsEvaluator(), new JsonEvaluator(), new CitationEvaluator(), new JudgeEvaluator(new LlmJudge(judgeClient)) };
var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
var allPassed = true;

if (suite is "triage" or "all")
{
    var cases = Load("triage.jsonl");
    var system = PromptTemplate.Render(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Prompts", "triage.system.md")),
        new Dictionary<string, string> { ["refund_limit"] = "5,000 MXN" });
    var report = await EvalRunner.RunAsync(cases, async (c, ct) =>
    {
        var t = await StructuredExtractor.ExtractAsync<TicketTriage>(chat, system, c.Input, TicketTriage.Validate, cancellationToken: ct);
        return JsonSerializer.Serialize(t, json);
    }, evaluators);
    allPassed &= Print("triage", report);
}

if (suite is "rag" or "all")
{
    var index = new InMemoryVectorIndex();
    var dir = Path.Combine(AppContext.BaseDirectory, "data", "handbook");
    var chunks = Directory.GetFiles(dir, "*.md").Order().SelectMany(f => MarkdownChunker.Chunk(Path.GetFileName(f), File.ReadAllText(f))).ToList();
    var vectors = await embeddings.GenerateAsync(chunks.Select(c => c.EmbeddingText));
    for (var i = 0; i < chunks.Count; i++) index.Add(chunks[i], vectors[i].Vector);
    var rag = new RagService(chat, embeddings, index);

    // Run RAG first so each case knows how many sources its answer was given (for the citation check).
    var answers = new Dictionary<string, RagAnswer>();
    var cases = new List<EvalCase>();
    foreach (var c in Load("rag.jsonl"))
    {
        var a = await rag.AskAsync(c.Input);
        answers[c.Id] = a;
        cases.Add(c with { SourceCount = a.SourcesUsed });
    }
    var report = await EvalRunner.RunAsync(cases, (c, _) => Task.FromResult(answers[c.Id].Answer), evaluators);
    allPassed &= Print("rag", report);
}

return allPassed ? 0 : 1;

List<EvalCase> Load(string file) =>
    File.ReadLines(Path.Combine(AppContext.BaseDirectory, "datasets", file))
        .Where(l => !string.IsNullOrWhiteSpace(l))
        .Select(l => JsonSerializer.Deserialize<EvalCase>(l, json)!)
        .ToList();

bool Print(string name, EvalReport report)
{
    Console.WriteLine($"\n=== {name}: {report.PassRate:P0} passed (threshold {threshold:P0}) ===");
    foreach (var r in report.Results)
    {
        Console.WriteLine($"{(r.Passed ? "PASS" : "FAIL")}  {r.CaseId}");
        if (r.Error is not null) Console.WriteLine($"      error: {r.Error}");
        foreach (var s in r.Scores.Where(s => !s.Passed)) Console.WriteLine($"      {s.Evaluator}: {s.Reason}");
    }
    return report.MeetsThreshold(threshold);
}
