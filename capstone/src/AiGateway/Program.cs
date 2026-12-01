using System.Threading.RateLimiting;
using AiGateway.Chat;
using AiGateway.Configuration;
using AiGateway.Health;
using AiGateway.Llm;
using AiGateway.Mcp;
using AiGateway.Observability;
using AiGateway.Providers;
using AiGateway.Rag;
using AiGateway.Routing;
using AiGateway.Security;
using AiGateway.Structured;
using AiGateway.Tools;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

// ---- Configuration: appsettings.json < appsettings.{Environment}.json < user secrets (Development) < environment variables
builder.Services.AddOptions<GatewayOptions>().Bind(builder.Configuration.GetSection(GatewayOptions.Section));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddHttpContextAccessor();

// ---- Core services
builder.Services.AddSingleton<ModelRouter>();
builder.Services.AddSingleton<IProviderClientFactory, DefaultProviderClientFactory>();
builder.Services.AddSingleton<GatewayChatClients>();
builder.Services.AddSingleton<IUsageStore, InMemoryUsageStore>();
builder.Services.AddSingleton(sp => new CostCalculator(sp.GetRequiredService<IOptions<GatewayOptions>>().Value.Prices.ToDictionary(p => p.Model, p => (ModelPrice)p, StringComparer.OrdinalIgnoreCase)));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSingleton(sp => new ToolRegistry(BuiltInTools.All()));
builder.Services.AddHostedService<McpToolLoader>();

// ---- RAG (Module 08)
builder.Services.AddSingleton<InMemoryVectorIndex>();
builder.Services.AddSingleton<HandbookIndexer>();
builder.Services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(sp =>
{
    var o = sp.GetRequiredService<IOptions<GatewayOptions>>().Value;
    return ChatClientFactory.CreateEmbeddingGenerator(o.Providers[o.EmbeddingProvider]);
});

// ---- MCP server (Module 05): the same setup `dotnet new mcpserver --transport remote` generates.
builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true) // MCP spec 2026-07-28 is stateless; no server-to-client requests needed
    .WithTools<GatewayMcpTools>();

// ---- Rate limiting (Module 06)
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy(RateLimitPolicy.PolicyName, http => RateLimitPolicy.GetPartition(http.GetClient()));
    o.OnRejected = (ctx, _) =>
    {
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            ctx.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        return ValueTask.CompletedTask;
    };
});

// ---- Health (Course 2 uses these for Kubernetes probes)
builder.Services.AddHealthChecks().AddCheck<ConfigurationHealthCheck>("configuration", tags: ["ready"]);

// ---- OpenTelemetry (Module 07). Export with OTEL_EXPORTER_OTLP_ENDPOINT, e.g. to the Aspire dashboard or Jaeger.
var otel = builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(builder.Configuration["OTEL_SERVICE_NAME"] ?? "ai-gateway"))
    .WithTracing(t => t.AddSource(GatewayTelemetry.SourceName).AddSource("Experimental.Microsoft.Extensions.AI").AddAspNetCoreInstrumentation().AddHttpClientInstrumentation())
    .WithMetrics(m => m.AddMeter(GatewayTelemetry.SourceName).AddMeter("Experimental.Microsoft.Extensions.AI").AddAspNetCoreInstrumentation());
if (!string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]))
    otel.UseOtlpExporter();

var app = builder.Build();

// ---- Lethal-trifecta check at startup (Module 10): refuse to start with a dangerous tool configuration.
{
    var options = app.Services.GetRequiredService<IOptions<GatewayOptions>>().Value;
    var registry = app.Services.GetRequiredService<ToolRegistry>();
    foreach (var client in options.Clients)
    {
        // search_handbook-style RAG over internal docs means the conversation can contain private data.
        var result = TrifectaCheck.Evaluate(registry.GetToolsFor(client), ToolCapabilities.ReadsPrivateData);
        if (result.Violates)
            throw new InvalidOperationException($"Client '{client.Id}' combines the lethal trifecta: {string.Join("; ", result.Explanation)}");
    }
}

// ---- Errors: friendly messages for lab TODOs and bad requests; secrets never echoed back.
app.UseExceptionHandler(errors => errors.Run(async http =>
{
    var ex = http.Features.Get<IExceptionHandlerFeature>()?.Error;
    var secrets = app.Services.GetRequiredService<IOptions<GatewayOptions>>().Value.Clients.Select(c => c.ApiKey)
        .Concat(app.Services.GetRequiredService<IOptions<GatewayOptions>>().Value.Providers.Values.Select(p => p.ApiKey ?? ""));
    var (status, message) = ex switch
    {
        NotImplementedException nie => (StatusCodes.Status501NotImplemented, $"Not implemented yet — this is a lab TODO. {nie.Message}"),
        InvalidChatRequestException or UnknownModelException or ContextBudgetExceededException => (StatusCodes.Status400BadRequest, ex.Message),
        StructuredOutputException so => (StatusCodes.Status502BadGateway, $"{so.Message} {string.Join("; ", so.Errors)}"),
        AllProvidersFailedException => (StatusCodes.Status503ServiceUnavailable, "All model providers failed. Is Ollama running? (ollama serve)"),
        HttpRequestException => (StatusCodes.Status503ServiceUnavailable, "Could not reach the model provider. Is Ollama running? (ollama serve)"),
        _ => (StatusCodes.Status500InternalServerError, "Unexpected error."),
    };
    http.Response.StatusCode = status;
    await http.Response.WriteAsJsonAsync(new { error = SecretRedactor.Redact(message, secrets) });
}));

app.UseMiddleware<ApiKeyAuthentication>();
app.UseRateLimiter();

app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
app.MapGet("/", () => Results.Text("AI Gateway (Course 1). See /health/ready, POST /v1/chat, POST /mcp."));
app.MapGatewayEndpoints();
app.MapMcp("/mcp").RequireRateLimiting(RateLimitPolicy.PolicyName);

app.Run();

/// <summary>Exposed so integration tests can start the app with WebApplicationFactory.</summary>
public partial class Program;
