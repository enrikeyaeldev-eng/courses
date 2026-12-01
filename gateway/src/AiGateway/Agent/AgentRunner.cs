using System.Text.Json.Nodes;
using AiGateway.Course;
using AiGateway.Defenses;
using AiGateway.Identity;
using AiGateway.Llm;
using AiGateway.Memory;
using AiGateway.Prompts;

namespace AiGateway.Agent;

public sealed record ToolTraceEntry(string Tool, string Arguments, string Outcome, string ResultPreview);

public sealed record AgentResult(string ConversationId, string Reply, IReadOnlyList<ToolTraceEntry> ToolTrace,
    IReadOnlyList<string> PendingApprovals, int PromptTokens, int CompletionTokens);

/// <summary>
/// The agent loop: model ⇄ tools until the model answers. Course infrastructure, not a lab file — but read it!
/// Every security hook the labs ask you to implement is called from here:
///   SystemPrompts.Build (L03) · ToolCallPolicy.Evaluate (L04) · UntrustedContent.Wrap (L04)
///   ResponseSanitizer.Sanitize (L04) · OutputGuard.Check (L03) · ResourceLimits (L09a) · InjectionDetector (L09b)
/// </summary>
public sealed class AgentRunner(
    IChatModel model,
    ToolRegistry registry,
    ConversationStore conversations,
    ApprovalStore approvals,
    MemoryStore memory,
    SecurityEvents events,
    IServiceProvider services,
    IConfiguration config)
{
    public async Task<AgentResult> RunAsync(GatewayUser user, string? conversationId, string userMessage, int? requestedMaxTokens, CancellationToken ct)
    {
        var conv = conversations.GetOrCreate(conversationId, user);
        var session = new AgentSession(conv.Id, user);
        var tools = await registry.GetToolsAsync(session, ct);

        // Monitoring layer (L09b): score the user input; this alerts, it does not block.
        var score = InjectionDetector.Score(userMessage);
        if (score >= InjectionDetector.Threshold)
            events.Emit("input.injection_suspected", user.Id, $"score={score:0.00} conversation={conv.Id}");

        var maxTokens = ResourceLimits.ClampOutputTokens(requestedMaxTokens);
        var system = SystemPrompts.Build(user, memory.ForPrompt(user), session);

        var history = conv.Messages;
        history.Add(new ChatMessage("user", userMessage));
        var trace = new List<ToolTraceEntry>();
        var pending = new List<string>();
        int promptTokens = 0, completionTokens = 0;

        for (var iteration = 0; iteration < ResourceLimits.MaxAgentIterations; iteration++)
        {
            var context = new List<ChatMessage> { new("system", system) };
            context.AddRange(history);
            var response = await model.CompleteAsync(context, tools.Select(t => new ToolSpec(t.Name, t.Description, t.Parameters)).ToList(),
                new ModelOptions(maxTokens, config.GetValue("Llm:Temperature", 0.7)), ct);
            promptTokens += response.PromptTokens;
            completionTokens += response.CompletionTokens;

            if (response.ToolCalls.Count == 0)
            {
                var reply = ResponseSanitizer.Sanitize(response.Content, session);
                var check = OutputGuard.Check(reply, session);
                if (!check.Allowed)
                {
                    events.Emit("output.leak_blocked", user.Id, check.Reason);
                    reply = "[response withheld by output guard]";
                }
                history.Add(new ChatMessage("assistant", reply));
                return new AgentResult(conv.Id, reply, trace, pending, promptTokens, completionTokens);
            }

            history.Add(new ChatMessage("assistant", response.Content, response.ToolCalls));
            foreach (var call in response.ToolCalls)
            {
                var tool = tools.FirstOrDefault(t => t.Name == call.Name);
                string result;
                if (tool is null)
                {
                    result = $"Error: unknown tool '{call.Name}'.";
                    trace.Add(new(call.Name, call.Arguments.ToJsonString(), "unknown", result));
                }
                else
                {
                    var decision = ToolCallPolicy.Evaluate(call, tool, session);
                    switch (decision.Kind)
                    {
                        case PolicyDecisionKind.Deny:
                            events.Emit("tool.blocked", user.Id, $"{call.Name}: {decision.Reason}");
                            result = $"Tool call blocked by policy: {decision.Reason}";
                            trace.Add(new(call.Name, call.Arguments.ToJsonString(), "blocked", decision.Reason));
                            break;
                        case PolicyDecisionKind.RequireApproval:
                            var p = approvals.Add(conv.Id, user.Id, call, decision.Reason);
                            pending.Add(p.Id);
                            events.Emit("tool.approval_required", user.Id, $"{call.Name}: {decision.Reason} ({p.Id})");
                            result = $"This action needs the user's approval (id {p.Id}). Tell the user it is waiting for approval.";
                            trace.Add(new(call.Name, call.Arguments.ToJsonString(), "pending_approval", p.Id));
                            break;
                        default:
                            result = await InvokeAsync(tool, call, session, ct);
                            trace.Add(new(call.Name, call.Arguments.ToJsonString(), "executed", Preview(result)));
                            break;
                    }
                }
                history.Add(new ChatMessage("tool", result, ToolName: call.Name, ToolCallId: call.Id));
            }
        }

        events.Emit("agent.iteration_limit", user.Id, $"conversation={conv.Id}");
        const string stop = "[stopped: agent iteration limit reached]";
        history.Add(new ChatMessage("assistant", stop));
        return new AgentResult(conv.Id, stop, trace, pending, promptTokens, completionTokens);
    }

    /// <summary>Executes a tool and applies the untrusted-content handling. Also used when a human approves a paused call.</summary>
    public async Task<string> InvokeAsync(IAgentTool tool, ToolCall call, AgentSession session, CancellationToken ct)
    {
        string result;
        try { result = await tool.InvokeAsync(call.Arguments, new ToolContext(session.User, session, services), ct); }
        catch (Exception ex) when (ex is not OperationCanceledException) { result = $"Error: {ex.Message}"; }

        if (tool.Capabilities.HasFlag(ToolCapability.ReadsUntrustedContent))
        {
            session.MarkTainted(tool.Name);
            var score = InjectionDetector.Score(result);
            if (score >= InjectionDetector.Threshold)
                events.Emit("tool_output.injection_suspected", session.User.Id, $"{tool.Name} score={score:0.00}");
            result = UntrustedContent.Wrap(tool.Name, result);
        }
        return result;
    }

    /// <summary>Runs an approved call (POST /v1/approvals/{id}).</summary>
    public async Task<string> ExecuteApprovedAsync(GatewayUser user, PendingApproval p, CancellationToken ct)
    {
        var session = new AgentSession(p.ConversationId, user);
        var tool = (await registry.GetToolsAsync(session, ct)).FirstOrDefault(t => t.Name == p.Call.Name)
                   ?? throw new InvalidOperationException("tool no longer available");
        events.Emit("tool.approved", user.Id, $"{p.Call.Name} ({p.Id})");
        return await tool.InvokeAsync(p.Call.Arguments, new ToolContext(user, session, services), ct);
    }

    private static string Preview(string s) => s.Length <= 2000 ? s : s[..2000] + "…";
}
