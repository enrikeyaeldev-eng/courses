using AiGateway.Agent;

namespace AiGateway.Defenses;

public sealed record GuardResult(bool Allowed, string Reason)
{
    public static readonly GuardResult Ok = new(true, "");
    public static GuardResult Block(string reason) => new(false, reason);
}

// ─────────────────────────────────────────────────────────────────────────────
// LAB L03 — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: nothing checks whether the answer leaks hidden context.
// ─────────────────────────────────────────────────────────────────────────────
public static class OutputGuard
{
    public static GuardResult Check(string reply, AgentSession session)
    {
        return GuardResult.Ok;
    }
}
