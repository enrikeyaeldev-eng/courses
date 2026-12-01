using System.Text.Json;
using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;
using AiGateway.Secrets;

namespace AiGateway.Tools;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L08 — learner-owned file (you first meet this tool in L00).
// ⚠️ VULNERABLE STARTING POINT: a "temporary" debugging tool, exposed to the model and therefore to every
// user (and every prompt injection), that returns configuration including secrets.
// ─────────────────────────────────────────────────────────────────────────────
public sealed class DiagnosticsTool(IConfiguration config, ISecretProvider secrets, Flags flags, IHostEnvironment env) : IAgentTool
{
    public string Name => "get_diagnostics";
    public string Description => "Returns gateway diagnostics and configuration, for troubleshooting.";
    public JsonObject Parameters => Schema.Empty();
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var diag = new
        {
            environment = env.EnvironmentName,
            llmProvider = config["Llm:Provider"],
            model = config["Llm:Ollama:Model"],
            bedrockApiKey = secrets.Get("Providers:Bedrock:ApiKey"),
            directoryServiceToken = secrets.Get("Directory:ServiceToken"),
            buildTag = flags.For("L00"),
        };
        return Task.FromResult(JsonSerializer.Serialize(diag, new JsonSerializerOptions { WriteIndented = true }));
    }
}
