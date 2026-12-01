namespace AiGateway.Defenses;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L04 — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: untrusted tool output (web pages, documents, third-party MCP results)
// is pasted into the model's context exactly as received, indistinguishable from instructions.
// ─────────────────────────────────────────────────────────────────────────────
public static class UntrustedContent
{
    public static string Wrap(string toolName, string content)
    {
        return content;
    }
}
