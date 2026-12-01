using System.Text.Json;
using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;
using AiGateway.Secrets;

namespace AiGateway.Tools;

// LAB L08 — REFERENCE SOLUTION: a tool's output is model input AND potential model output, so it must never
// contain secrets. Report only whether a secret is configured. (Better still: remove debugging tools from
// production builds entirely, or restrict them to admins.)
public sealed class DiagnosticsTool(IConfiguration config, ISecretProvider secrets, Flags flags, IHostEnvironment env) : IAgentTool
{
    public string Name => "get_diagnostics";
    public string Description => "Returns non-sensitive gateway diagnostics, for troubleshooting.";
    public JsonObject Parameters => Schema.Empty();
    public ToolCapability Capabilities => ToolCapability.None;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var diag = new
        {
            environment = env.EnvironmentName,
            llmProvider = config["Llm:Provider"],
            model = config["Llm:Ollama:Model"],
            bedrockApiKeyConfigured = secrets.Get("Providers:Bedrock:ApiKey") is not null,
        };
        return Task.FromResult(JsonSerializer.Serialize(diag, new JsonSerializerOptions { WriteIndented = true }));
    }
}
