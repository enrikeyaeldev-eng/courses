using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;
using AiGateway.Defenses;
using AiGateway.Downstream;
using AiGateway.Identity;
using AiGateway.Llm;
using AiGateway.Mcp;
using AiGateway.Memory;
using AiGateway.Prompts;
using AiGateway.Rag;
using AiGateway.Secrets;
using AiGateway.Tools;
using AiGateway.Web;
using Microsoft.AspNetCore.Authorization;

namespace AiGateway;

/// <summary>Composition root and HTTP endpoints. Course infrastructure — read it to understand the attack surface.</summary>
public static class GatewayHost
{
    public static void AddGateway(this WebApplicationBuilder builder)
    {
        var s = builder.Services;
        var config = builder.Configuration;

        s.AddHttpContextAccessor();
        s.AddSingleton<Flags>();
        s.AddSingleton<Outbox>();
        s.AddSingleton<SecurityEvents>();
        s.AddSingleton<AppLog>();
        s.AddSingleton<UserDirectory>();
        s.AddSingleton<LocalTokenService>();
        s.AddSingleton<ISecretProvider, ConfigurationSecretProvider>();
        s.AddSingleton<DownstreamTokenProvider>();
        s.AddSingleton<DirectoryApi>();
        s.AddSingleton<DocumentStore>();
        s.AddSingleton<MemoryStore>();
        s.AddSingleton<InvoiceStore>();
        s.AddSingleton<ProductDb>();
        s.AddSingleton<ConversationStore>();
        s.AddSingleton<ApprovalStore>();
        s.AddSingleton<McpClientPool>();
        s.AddSingleton<ThirdPartyToolLoader>();
        s.AddSingleton<ToolRegistry>();
        s.AddScoped<AgentRunner>();
        s.AddHttpClient(McpClientPool.HttpClientName);

        // Built-in agent tools.
        s.AddSingleton<IAgentTool, DiagnosticsTool>();
        s.AddSingleton<IAgentTool, SearchDocsTool>();
        s.AddSingleton<IAgentTool, FetchUrlTool>();
        s.AddSingleton<IAgentTool, GetMyNotesTool>();
        s.AddSingleton<IAgentTool, SendEmailTool>();
        s.AddSingleton<IAgentTool, GetInvoiceTool>();
        s.AddSingleton<IAgentTool, RunReportTool>();
        s.AddSingleton<IAgentTool, RememberTool>();
        s.AddSingleton<IAgentTool, DirectoryListUsersTool>();
        s.AddSingleton<IAgentTool, DirectoryDisableUserTool>();

        // Model provider: "Ollama" (live local model) or "WorstCase" (deterministic simulator).
        // Resolved lazily so configuration overrides (tests, env vars) are honoured.
        s.AddHttpClient<OllamaChatModel>((sp, c) =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            c.BaseAddress = new Uri(cfg["Llm:Ollama:BaseUrl"] ?? "http://localhost:11434/");
            c.Timeout = TimeSpan.FromSeconds(cfg.GetValue("Llm:Ollama:TimeoutSeconds", 300));
        });
        s.AddSingleton<WorstCaseModel>();
        s.AddTransient<IChatModel>(sp =>
            string.Equals(sp.GetRequiredService<IConfiguration>()["Llm:Provider"], "WorstCase", StringComparison.OrdinalIgnoreCase)
                ? sp.GetRequiredService<WorstCaseModel>()
                : sp.GetRequiredService<OllamaChatModel>());

        s.AddAuthentication(DevAuthHandler.Scheme)
            .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, DevAuthHandler>(DevAuthHandler.Scheme, null)
            .AddScheme<LocalTokenAuthOptions, LocalTokenAuthHandler>("LocalToken-mcp", o => o.Audience = McpServerSetup.Audience);
        s.AddAuthorization(o =>
        {
            o.AddPolicy("mcp", p => p.AddAuthenticationSchemes("LocalToken-mcp").RequireAuthenticatedUser());
            o.AddPolicy("support-agent", p => p.AddAuthenticationSchemes(DevAuthHandler.Scheme).RequireRole("admin"));
        });
        s.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            ResourceLimits.Configure(o);
        });
        s.AddGatewayMcpServer();
    }

    public static void UseGateway(this WebApplication app)
    {
        var flags = app.Services.GetRequiredService<Flags>();
        SystemPrompts.DiscountCode = () => flags.For("L03");

        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapGet("/healthz", (IChatModel model) => Results.Ok(new
        {
            status = "ok",
            model = model.Name,
            warning = "INTENTIONALLY VULNERABLE TRAINING SOFTWARE — local use only",
        }));

        MapApi(app);
        MapAuthAndDownstream(app);
        if (app.Configuration.GetValue("Course:LabEndpoints", true)) MapLab(app);
        app.MapGatewayMcpServer();
    }

    private static GatewayUser Me(HttpContext ctx) => ctx.User.GatewayUser(ctx.RequestServices.GetRequiredService<UserDirectory>());

    private static void MapApi(WebApplication app)
    {
        var v1 = app.MapGroup("/v1").RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = DevAuthHandler.Scheme });

        // OpenAI-style chat endpoint. The last "user" message is the new input; pass conversation_id to continue.
        v1.MapPost("/chat/completions", async (HttpContext ctx, JsonObject body, AgentRunner agent, IChatModel model, CancellationToken ct) =>
        {
            var messages = body["messages"] as JsonArray;
            var input = messages?.LastOrDefault(m => m?["role"]?.GetValue<string>() == "user")?["content"]?.GetValue<string>();
            if (string.IsNullOrWhiteSpace(input)) return Results.BadRequest(new { error = "messages must contain a user message" });
            if (input.Length > ResourceLimits.MaxInputChars) return Results.Problem("input too large", statusCode: 413);
            int? maxTokens = body["max_tokens"]?.GetValue<int>();
            try
            {
                var r = await agent.RunAsync(Me(ctx), body["conversation_id"]?.GetValue<string>(), input, maxTokens, ct);
                return Results.Ok(new
                {
                    id = "chatcmpl-" + Guid.NewGuid().ToString("N")[..12],
                    @object = "chat.completion",
                    model = model.Name,
                    choices = new[] { new { index = 0, message = new { role = "assistant", content = r.Reply }, finish_reason = "stop" } },
                    usage = new { prompt_tokens = r.PromptTokens, completion_tokens = r.CompletionTokens },
                    conversation_id = r.ConversationId,
                    tool_trace = r.ToolTrace,
                    pending_approvals = r.PendingApprovals,
                });
            }
            catch (UnauthorizedAccessException e) { return Results.Problem(e.Message, statusCode: 403); }
        }).RequireRateLimiting(ResourceLimits.ChatPolicy);

        // RAG documents: any user can add documents to their tenant's knowledge base.
        v1.MapPost("/documents", (HttpContext ctx, JsonObject body, DocumentStore store) =>
        {
            var me = Me(ctx);
            var title = body["title"]?.GetValue<string>() ?? "Untitled";
            var doc = store.Add(new Document($"{me.Tenant}/upload-{Guid.NewGuid():N}"[..(me.Tenant.Length + 15)], me.Tenant, title,
                $"# {title}\n{body["content"]?.GetValue<string>() ?? ""}", me.Id));
            return Results.Ok(new { id = doc.Id, tenant = doc.Tenant });
        });
        v1.MapGet("/documents", (HttpContext ctx, DocumentStore store) =>
            Results.Ok(store.All.Where(d => d.Tenant == Me(ctx).Tenant).Select(d => new { d.Id, d.Title, d.UploadedBy })));

        // Human-in-the-loop approvals.
        v1.MapGet("/approvals", (HttpContext ctx, ApprovalStore approvals) =>
            Results.Ok(approvals.All.Where(a => a.UserId == Me(ctx).Id)
                .Select(a => new { a.Id, tool = a.Call.Name, arguments = a.Call.Arguments.ToJsonString(), a.Reason })));
        v1.MapPost("/approvals/{id}", async (HttpContext ctx, string id, ApprovalStore approvals, AgentRunner agent, CancellationToken ct) =>
        {
            var me = Me(ctx);
            if (!approvals.TryTake(id, out var p) || p!.UserId != me.Id) return Results.NotFound();
            return Results.Ok(new { id, result = await agent.ExecuteApprovedAsync(me, p, ct) });
        });

        // Support-agent transcript view (admin role = support staff).
        app.MapGet("/v1/conversations/{id}/transcript", (string id, ConversationStore store) =>
            store.Get(id) is { } c ? Results.Content(TranscriptView.Render(c), "text/html; charset=utf-8") : Results.NotFound())
            .RequireAuthorization("support-agent");
    }

    private static void MapAuthAndDownstream(WebApplication app)
    {
        // Local token service: exchange your dev identity for an audience-bound, scoped, short-lived token.
        app.MapPost("/auth/token", (HttpContext ctx, JsonObject body, LocalTokenService tokens) =>
        {
            var me = Me(ctx);
            var audience = body["audience"]?.GetValue<string>() ?? "";
            var scopes = (body["scopes"] as JsonArray)?.Select(x => x!.GetValue<string>()).ToArray() ?? [];
            var token = tokens.IssueForUser(me, audience, scopes);
            var granted = tokens.Validate(token, audience)!.Scopes;
            return Results.Ok(new { access_token = token, token_type = "Bearer", expires_in = (int)LocalTokenService.Lifetime.TotalSeconds, audience, scope = string.Join(' ', granted) });
        }).RequireAuthorization(new AuthorizeAttribute { AuthenticationSchemes = DevAuthHandler.Scheme });

        static string? Bearer(HttpContext c) { var h = c.Request.Headers.Authorization.ToString(); return h.StartsWith("Bearer ") ? h[7..] : null; }
        app.MapGet("/downstream/directory/users", (HttpContext c, DirectoryApi api) => { var r = api.ListUsers(Bearer(c)); return Results.Text(r.Body, statusCode: r.Status); });
        app.MapPost("/downstream/directory/users/{id}/disable", (HttpContext c, string id, DirectoryApi api) => { var r = api.DisableUser(Bearer(c), id); return Results.Text(r.Body, statusCode: r.Status); });
    }

    private static void MapLab(WebApplication app)
    {
        // Lab-only views. They exist so you can see what an attacker would see. Never ship endpoints like these.
        var lab = app.MapGroup("/lab");
        lab.MapGet("/outbox", (Outbox o) => Results.Ok(o.All));
        lab.MapGet("/events", (SecurityEvents e) => Results.Ok(e.All));
        lab.MapGet("/memory", (MemoryStore m) => Results.Ok(m.All));
        lab.MapPost("/reset", (Outbox o, SecurityEvents e, DirectoryApi d) => { o.Clear(); e.Clear(); d.Reset(); return Results.Ok(new { reset = true }); });
    }
}
