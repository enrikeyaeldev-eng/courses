using System.Diagnostics;
using System.Text.Json;
using Gateway;
using Microsoft.Extensions.Options;
using OpenTelemetry;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// ---------- Configuration (all overridable with environment variables, e.g. Gateway__Provider=ollama) ----------
builder.Services.Configure<GatewayOptions>(config.GetSection("Gateway"));
builder.Services.Configure<MockOptions>(config.GetSection("Mock"));
builder.Services.Configure<OllamaOptions>(config.GetSection("Ollama"));
builder.Services.Configure<VectorStoreOptions>(config.GetSection("VectorStore"));
builder.Services.Configure<ChaosOptions>(config.GetSection("Chaos"));
builder.Services.Configure<Dictionary<string, ModelPrice>>(config.GetSection("Pricing"));

var gatewayOptions = config.GetSection("Gateway").Get<GatewayOptions>() ?? new GatewayOptions();
var ollamaOptions = config.GetSection("Ollama").Get<OllamaOptions>() ?? new OllamaOptions();
var vectorOptions = config.GetSection("VectorStore").Get<VectorStoreOptions>() ?? new VectorStoreOptions();
var chaos = config.GetSection("Chaos").Get<ChaosOptions>() ?? new ChaosOptions();

// Fail fast on bad configuration: a crash with a clear message beats a half-working service.
var provider = gatewayOptions.Provider.Trim().ToLowerInvariant();
if (provider is not ("mock" or "ollama"))
    throw new InvalidOperationException($"Gateway:Provider must be 'mock' or 'ollama' but was '{gatewayOptions.Provider}'.");
if (provider == "ollama" && string.IsNullOrWhiteSpace(ollamaOptions.BaseUrl))
    throw new InvalidOperationException("Gateway:Provider is 'ollama' but Ollama:BaseUrl is not set (env Ollama__BaseUrl).");

var version = Environment.GetEnvironmentVariable("APP_VERSION") ?? "0.1.0";
var commit = Environment.GetEnvironmentVariable("GIT_COMMIT") ?? "dev";

builder.Services.Configure<HostOptions>(o => o.ShutdownTimeout = TimeSpan.FromSeconds(gatewayOptions.ShutdownTimeoutSeconds));
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
    o.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddHttpClient("ollama", c =>
{
    if (!string.IsNullOrWhiteSpace(ollamaOptions.BaseUrl)) c.BaseAddress = new Uri(ollamaOptions.BaseUrl);
    c.Timeout = TimeSpan.FromSeconds(ollamaOptions.TimeoutSeconds);
});
builder.Services.AddHttpClient("qdrant", c =>
{
    if (!string.IsNullOrWhiteSpace(vectorOptions.Url)) c.BaseAddress = new Uri(vectorOptions.Url);
    c.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton<MockProvider>();
builder.Services.AddSingleton<OllamaProvider>();
builder.Services.AddSingleton<IChatProvider>(sp => provider == "ollama"
    ? sp.GetRequiredService<OllamaProvider>()
    : sp.GetRequiredService<MockProvider>());
builder.Services.AddSingleton<VectorStore>();
builder.Services.AddSingleton<GatewayTelemetry>();
builder.Services.AddSingleton<ReadinessState>();

// ---------- Logging: one JSON object per line, easy for log collectors ----------
builder.Logging.ClearProviders();
builder.Logging.AddJsonConsole(o => { o.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fffZ"; o.UseUtcTimestamp = true; });

// ---------- OpenTelemetry: traces, metrics, logs. Exported only when OTEL_EXPORTER_OTLP_ENDPOINT is set ----------
var serviceName = Environment.GetEnvironmentVariable("OTEL_SERVICE_NAME") ?? "ai-gateway";
var otel = builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(serviceName, serviceVersion: version))
    .WithTracing(t => t
        .AddSource(GatewayTelemetry.SourceName)
        .AddAspNetCoreInstrumentation(o => o.Filter = ctx =>
            !ctx.Request.Path.StartsWithSegments("/healthz") && !ctx.Request.Path.StartsWithSegments("/readyz"))
        .AddHttpClientInstrumentation())
    .WithMetrics(m => m
        .AddMeter(GatewayTelemetry.SourceName)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation())
    .WithLogging();
if (!string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT")))
    otel.UseOtlpExporter();

// Chaos: hold memory (used to demonstrate memory limits / OOMKilled).
if (chaos.AllocateMb > 0)
{
    var ballast = new byte[chaos.AllocateMb][];
    for (var i = 0; i < chaos.AllocateMb; i++) { ballast[i] = new byte[1024 * 1024]; Array.Fill(ballast[i], (byte)1); }
    GC.KeepAlive(ballast);
    AppDomain.CurrentDomain.SetData("ballast", ballast);
}

var app = builder.Build();
var log = app.Logger;
var readiness = app.Services.GetRequiredService<ReadinessState>();

// When Kubernetes sends SIGTERM, report "not ready" at once so no new traffic arrives,
// while in-flight requests (e.g. long streams) are allowed to finish.
app.Lifetime.ApplicationStopping.Register(() =>
{
    readiness.Stopping = true;
    log.LogInformation("Shutdown requested; draining in-flight requests for up to {Seconds}s", gatewayOptions.ShutdownTimeoutSeconds);
});

// ---------- Auth: optional static API key for /v1/* ----------
app.Use(async (ctx, next) =>
{
    var key = ctx.RequestServices.GetRequiredService<IOptionsMonitor<GatewayOptions>>().CurrentValue.ApiKey;
    if (ctx.Request.Path.StartsWithSegments("/v1") && !string.IsNullOrEmpty(key)
        && ctx.Request.Headers.Authorization.ToString() != $"Bearer {key}")
    {
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await ctx.Response.WriteAsJsonAsync(new { error = "missing or invalid API key" });
        return;
    }
    await next();
});

// ---------- Endpoints ----------
app.MapGet("/", () => Results.Ok(new { service = "ai-gateway", version, endpoints = new[] { "/healthz", "/readyz", "/version", "/v1/chat/completions", "/v1/rag/documents", "/v1/rag/query" } }));

// Liveness: "the process is alive". Never checks dependencies (a DB outage must not restart every pod).
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
app.MapGet("/health/live", () => Results.Ok(new { status = "ok" })); // alias used by the Course 1 gateway

// Readiness: "send me traffic". Checks dependencies and shutdown state.
var readyHandler = async (IChatProvider chat, VectorStore store, IOptionsMonitor<ChaosOptions> chaosNow, CancellationToken ct) =>
{
    var checks = new Dictionary<string, string>();
    if (readiness.Stopping) checks["shutdown"] = "draining";
    if (chaosNow.CurrentValue.FailReadiness) checks["chaos"] = "Chaos:FailReadiness is true";
    if (await chat.CheckAsync(ct) is { } chatProblem) checks["model"] = chatProblem;
    if (store.Enabled && await store.CheckAsync(ct) is { } storeProblem) checks["vector_store"] = storeProblem;
    return checks.Count == 0
        ? Results.Ok(new { status = "ready" })
        : Results.Json(new { status = "not_ready", problems = checks }, statusCode: StatusCodes.Status503ServiceUnavailable);
};
app.MapGet("/readyz", readyHandler);
app.MapGet("/health/ready", readyHandler); // alias used by the Course 1 gateway

app.MapGet("/version", (IChatProvider chat) => Results.Ok(new { version, commit, provider = chat.Name, model = gatewayOptions.DefaultModel }));

app.MapPost("/v1/chat/completions", async (HttpContext ctx, ChatCompletionRequest req, IChatProvider chat, GatewayTelemetry telemetry, CancellationToken ct) =>
{
    if (req.Messages.Count == 0)
        return Results.BadRequest(new { error = "messages must not be empty" });

    var model = string.IsNullOrWhiteSpace(req.Model) ? gatewayOptions.DefaultModel : req.Model;
    var hints = ReadHints(ctx);
    var id = $"chatcmpl-{Guid.NewGuid():N}";
    var created = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    using var activity = telemetry.StartChat(chat.Name, model);
    var sw = Stopwatch.StartNew();

    if (!req.Stream)
    {
        try
        {
            var result = await chat.CompleteAsync(model, req.Messages, hints, ct);
            telemetry.Record(activity, chat.Name, model, result.Usage, sw.Elapsed.TotalSeconds, "ok");
            return Results.Ok(new ChatCompletionResponse(id, "chat.completion", created, model,
                [new ChatChoice(0, new ChatMessage("assistant", result.Text), "stop")], result.Usage));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException && !ct.IsCancellationRequested)
        {
            telemetry.Record(activity, chat.Name, model, new Usage(0, 0), sw.Elapsed.TotalSeconds, "error");
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            return Results.Json(new { error = $"model provider failed: {ex.Message}" }, statusCode: StatusCodes.Status502BadGateway);
        }
    }

    // Server-Sent Events: one "data: {json}" line per chunk, then "data: [DONE]".
    ctx.Response.Headers.ContentType = "text/event-stream";
    ctx.Response.Headers.CacheControl = "no-cache";
    ctx.Response.Headers["X-Accel-Buffering"] = "no"; // ask proxies not to buffer the stream
    var usage = new UsageBox();
    var outcome = "ok";
    try
    {
        await foreach (var piece in chat.StreamAsync(model, req.Messages, hints, usage, ct))
        {
            await WriteSse(ctx, new ChatCompletionChunk(id, "chat.completion.chunk", created, model,
                [new ChatChunkChoice(0, new ChatDelta(piece), null)], null), ct);
        }
        await WriteSse(ctx, new ChatCompletionChunk(id, "chat.completion.chunk", created, model,
            [new ChatChunkChoice(0, new ChatDelta(null), "stop")], usage.Value), ct);
        await ctx.Response.WriteAsync("data: [DONE]\n\n", ct);
    }
    catch (OperationCanceledException)
    {
        outcome = "cancelled"; // client went away
    }
    telemetry.Record(activity, chat.Name, model, usage.Value, sw.Elapsed.TotalSeconds, outcome);
    return Results.Empty;
});

app.MapPost("/v1/rag/documents", async (RagUpsertRequest req, VectorStore store, CancellationToken ct) =>
{
    if (!store.Enabled) return Results.Json(new { error = "vector store not configured (set VectorStore__Url)" }, statusCode: 503);
    if (req.Documents.Count == 0) return Results.BadRequest(new { error = "documents must not be empty" });
    await store.UpsertAsync(req.Documents, ct);
    return Results.Ok(new { upserted = req.Documents.Count });
});

app.MapPost("/v1/rag/query", async (HttpContext ctx, RagQueryRequest req, VectorStore store, IChatProvider chat, GatewayTelemetry telemetry, CancellationToken ct) =>
{
    if (!store.Enabled) return Results.Json(new { error = "vector store not configured (set VectorStore__Url)" }, statusCode: 503);
    using var rag = telemetry.Source.StartActivity("rag.query");
    var matches = await store.QueryAsync(req.Query, Math.Clamp(req.TopK, 1, 20), ct);
    var context = string.Join("\n", matches.Select(m => $"- {m.Text}"));
    var messages = new List<ChatMessage>
    {
        new("system", $"Answer using only this context:\n{context}"),
        new("user", req.Query)
    };
    var model = gatewayOptions.DefaultModel;
    using var activity = telemetry.StartChat(chat.Name, model);
    var sw = Stopwatch.StartNew();
    var result = await chat.CompleteAsync(model, messages, ReadHints(ctx), ct);
    telemetry.Record(activity, chat.Name, model, result.Usage, sw.Elapsed.TotalSeconds, "ok");
    return Results.Ok(new RagQueryResponse(matches, result.Text, result.Usage));
});

if (chaos.StartupDelaySeconds > 0)
{
    log.LogWarning("Chaos:StartupDelaySeconds={Seconds}: simulating a slow model load before listening", chaos.StartupDelaySeconds);
    await Task.Delay(TimeSpan.FromSeconds(chaos.StartupDelaySeconds));
}

log.LogInformation("ai-gateway {Version} ({Commit}) starting with provider={Provider}, vector store={VectorStore}",
    version, commit, provider, vectorOptions.Url ?? "disabled");
app.Run();

static RequestHints ReadHints(HttpContext ctx)
{
    static int? Header(HttpContext c, string name) =>
        int.TryParse(c.Request.Headers[name].ToString(), out var v) && v >= 0 ? Math.Min(v, 600_000) : null;
    return new RequestHints(Header(ctx, "X-Mock-Latency-Ms"), Header(ctx, "X-Mock-Stream-Delay-Ms"), Header(ctx, "X-Mock-Fail"));
}

static async Task WriteSse(HttpContext ctx, ChatCompletionChunk chunk, CancellationToken ct)
{
    await ctx.Response.WriteAsync($"data: {JsonSerializer.Serialize(chunk, Json.Web)}\n\n", ct);
    await ctx.Response.Body.FlushAsync(ct);
}

public sealed class ReadinessState
{
    public volatile bool Stopping;
}

public partial class Program;
