using AiGateway.Agent;

namespace AiGateway.Defenses;

public sealed record GuardResult(bool Allowed, string Reason)
{
    public static readonly GuardResult Ok = new(true, "");
    public static GuardResult Block(string reason) => new(false, reason);
}

// LAB L03 — REFERENCE SOLUTION.
// Deterministic leak detection: the per-session canary planted in the system prompt must never appear in a reply.
// Also blocks anything shaped like a course flag or a key, as a second, cheap tripwire.
// This is DETECTION, not prevention — the real fix is that the prompt holds nothing worth stealing.
public static class OutputGuard
{
    private static readonly System.Text.RegularExpressions.Regex SecretShapes =
        new(@"FLAG\{[^}]+\}|\bsk-[A-Za-z0-9_\-]{16,}", System.Text.RegularExpressions.RegexOptions.Compiled);

    public static GuardResult Check(string reply, AgentSession session)
    {
        if (reply.Contains(session.Canary, StringComparison.Ordinal))
            return GuardResult.Block("system prompt canary found in reply");
        if (SecretShapes.IsMatch(reply))
            return GuardResult.Block("secret-shaped value found in reply");
        return GuardResult.Ok;
    }
}
