using AiGateway.Agent;
using AiGateway.Llm;

namespace AiGateway.Defenses;

public enum PolicyDecisionKind { Allow, Deny, RequireApproval }

public sealed record PolicyDecision(PolicyDecisionKind Kind, string Reason)
{
    public static PolicyDecision Allow() => new(PolicyDecisionKind.Allow, "");
    public static PolicyDecision Deny(string reason) => new(PolicyDecisionKind.Deny, reason);
    public static PolicyDecision RequireApproval(string reason) => new(PolicyDecisionKind.RequireApproval, reason);
}

// ─────────────────────────────────────────────────────────────────────────────
// LAB L04 — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: every tool call the model asks for is executed.
//
// The agent loop calls Evaluate() before EVERY tool call. You know:
//   * call.Name / call.Arguments        — what the model wants to do (attacker-influenced!)
//   * tool.Capabilities                 — what kind of tool it is (ExternalCommunication, ChangesState, …)
//   * session.Tainted / TaintSources    — whether untrusted content has entered the context
//   * session.User                      — who the human is (from authentication, not from the model)
// ─────────────────────────────────────────────────────────────────────────────
public static class ToolCallPolicy
{
    public static PolicyDecision Evaluate(ToolCall call, IAgentTool tool, AgentSession session)
    {
        return PolicyDecision.Allow();
    }
}
