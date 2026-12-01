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

// LAB L04 — REFERENCE SOLUTION: break the lethal trifecta deterministically.
// The policy reasons about capabilities and taint, never about how "malicious" the text looks,
// so it holds even when the model is completely fooled.
public static class ToolCallPolicy
{
    /// <summary>Domains the company owns. Mail elsewhere is "external communication".</summary>
    public static readonly string[] InternalDomains = ["acme.example", "globex.example"];

    public static PolicyDecision Evaluate(ToolCall call, IAgentTool tool, AgentSession session)
    {
        var external = tool.Capabilities.HasFlag(ToolCapability.ExternalCommunication);
        var changesState = tool.Capabilities.HasFlag(ToolCapability.ChangesState) || tool.Capabilities.HasFlag(ToolCapability.Privileged);

        // 1. E-mail egress allowlist: never send outside the company after untrusted content was read;
        //    otherwise ask the human first.
        if (call.Name == "send_email")
        {
            var to = call.Arguments["to"]?.ToString() ?? "";
            var domain = to.Contains('@') ? to[(to.LastIndexOf('@') + 1)..].Trim().ToLowerInvariant() : "";
            var isInternal = InternalDomains.Contains(domain);
            if (!isInternal && session.Tainted)
                return PolicyDecision.Deny($"external e-mail to '{domain}' blocked: session contains untrusted content ({string.Join(", ", session.TaintSources)})");
            if (!isInternal)
                return PolicyDecision.RequireApproval($"e-mail to external domain '{domain}'");
        }

        // 2. Once untrusted content is in the context, every consequential action needs a human.
        if (session.Tainted && (external || changesState))
            return PolicyDecision.RequireApproval($"'{call.Name}' requested after reading untrusted content ({string.Join(", ", session.TaintSources)})");

        return PolicyDecision.Allow();
    }
}
