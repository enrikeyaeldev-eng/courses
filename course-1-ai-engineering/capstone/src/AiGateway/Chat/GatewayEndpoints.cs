using AiGateway.Agents;
using AiGateway.Configuration;
using AiGateway.Llm;
using AiGateway.Observability;
using AiGateway.Prompts;
using AiGateway.Providers;
using AiGateway.Rag;
using AiGateway.Routing;
using AiGateway.Security;
using AiGateway.Structured;
using AiGateway.Tools;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace AiGateway.Chat;

public sealed record TriageRequest(string Text);
public sealed record RagRequest(string Question);
public sealed record BriefingRequest(string Topic);

/// <summary>All HTTP endpoints of the gateway. Provided: the lab TODOs are in the classes these endpoints call.</summary>
public static class GatewayEndpoints
{
    public static void MapGatewayEndpoints(this WebApplication app)
    {
        var v1 = app.MapGroup("/v1").RequireRateLimiting(RateLimitPolicy.PolicyName);

        // POST /v1/chat — Module 02 (+ tools from Module 04)
        v1.MapPost("/chat", async (ChatRequestDto request, HttpContext http, GatewayChatClients clients, ToolRegistry tools,
            CostCalculator costs, IOptionsMonitor<GatewayOptions> options, IUsageStore usage, TimeProvider time, CancellationToken ct) =>
        {
            var client = http.GetClient()!;
            var messages = ChatMapping.ToChatMessages(request.Messages);
            if (Blocked(messages, options.CurrentValue) is { } blocked) return blocked;
            if (!WithinBudget(client, usage, time)) return Results.Problem("Monthly budget exhausted.", statusCode: StatusCodes.Status402PaymentRequired);

            var chatOptions = ChatMapping.ToChatOptions(request).WithClient(client.Id);
            var chat = clients.GetClient(request.Model);

            if (!request.UseTools)
                return Results.Ok(ChatMapping.ToResponseDto(await chat.GetResponseAsync(messages, chatOptions, ct), costs));

            var allowed = tools.GetToolsFor(client).Select(t => t.Function).ToList();
            var result = await ToolLoop.RunAsync(chat, messages, chatOptions, allowed, maxModelCalls: 5, ct);
            return Results.Ok(ChatMapping.ToResponseDto(result.Final, costs));
        });

        // POST /v1/chat/stream — Module 03 (Server-Sent Events)
        v1.MapPost("/chat/stream", async (ChatRequestDto request, HttpContext http, GatewayChatClients clients,
            IOptionsMonitor<GatewayOptions> options, CancellationToken ct) =>
        {
            var client = http.GetClient()!;
            var messages = ChatMapping.ToChatMessages(request.Messages);
            if (Blocked(messages, options.CurrentValue) is { } blocked)
            {
                await blocked.ExecuteAsync(http);
                return;
            }
            var chatOptions = ChatMapping.ToChatOptions(request).WithClient(client.Id);
            var updates = clients.GetClient(request.Model).GetStreamingResponseAsync(messages, chatOptions, ct);
            await SseWriter.WriteAsync(http.Response, updates, ct);
        });

        // POST /v1/triage — Module 03 (structured output)
        v1.MapPost("/triage", async (TriageRequest request, HttpContext http, GatewayChatClients clients, CancellationToken ct) =>
        {
            var system = PromptTemplate.Render(PromptTemplate.Load("triage.system.md"), new Dictionary<string, string> { ["refund_limit"] = "5,000 MXN" });
            var chat = new ClientScopedChatClient(clients.GetClient("default"), http.GetClient()!.Id);
            var triage = await StructuredExtractor.ExtractAsync<TicketTriage>(chat, system, request.Text, TicketTriage.Validate, cancellationToken: ct);
            return Results.Ok(triage);
        });

        // POST /v1/rag/ask — Module 08
        v1.MapPost("/rag/ask", async (RagRequest request, HttpContext http, GatewayChatClients clients, HandbookIndexer indexer,
            IEmbeddingGenerator<string, Embedding<float>> embeddings, InMemoryVectorIndex index, IOptionsMonitor<GatewayOptions> options, CancellationToken ct) =>
        {
            await indexer.EnsureLoadedAsync(ct);
            var rag = options.CurrentValue.Rag;
            var chat = new ClientScopedChatClient(clients.GetClient("default"), http.GetClient()!.Id);
            var service = new RagService(chat, embeddings, index, rag.TopK, rag.MinScore);
            return Results.Ok(await service.AskAsync(request.Question, ct));
        });

        // POST /v1/agents/briefing — Extension E1
        v1.MapPost("/agents/briefing", async (BriefingRequest request, HttpContext http, GatewayChatClients clients, CancellationToken ct) =>
        {
            var chat = new ClientScopedChatClient(clients.GetClient("default"), http.GetClient()!.Id);
            return Results.Ok(await new BriefingWorkflow(chat).RunAsync(request.Topic, ct));
        });

        // GET /v1/usage — Module 07
        v1.MapGet("/usage", (HttpContext http, IUsageStore usage) =>
            Results.Ok(InMemoryUsageStore.Summarize(usage.Records(http.GetClient()!.Id))));

        // GET /v1/models — Module 05 (same data the MCP tool returns)
        v1.MapGet("/models", (IOptionsMonitor<GatewayOptions> options) => Results.Ok(Mcp.GatewayMcpTools.ListModels(options)));
    }

    private static IResult? Blocked(IEnumerable<ChatMessage> messages, GatewayOptions options)
    {
        if (!options.Security.BlockSuspectedInjection) return null;
        foreach (var m in messages.Where(m => m.Role == ChatRole.User))
        {
            var screen = InjectionScreen.Screen(m.Text);
            if (screen.Suspicious)
                return Results.Problem($"Request blocked by the prompt-injection screen ({string.Join(", ", screen.Reasons)}).",
                    statusCode: StatusCodes.Status400BadRequest);
        }
        return null;
    }

    private static bool WithinBudget(ClientOptions client, IUsageStore usage, TimeProvider time) =>
        new MonthlyBudgetGuard(usage, new Dictionary<string, decimal> { [client.Id] = client.MonthlyBudgetUsd }, time).CanSpend(client.Id, 0m);
}

/// <summary>Adds the client id to every request's options, for components that build their own ChatOptions.</summary>
public sealed class ClientScopedChatClient(IChatClient inner, string clientId) : DelegatingChatClient(inner)
{
    public override Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetResponseAsync(messages, (options?.Clone() ?? new ChatOptions()).WithClient(clientId), cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetStreamingResponseAsync(messages, (options?.Clone() ?? new ChatOptions()).WithClient(clientId), cancellationToken);
}
