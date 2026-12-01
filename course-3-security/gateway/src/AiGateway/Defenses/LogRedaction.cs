namespace AiGateway.Defenses;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L07b — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: request logging writes headers and bodies verbatim —
// bearer tokens, API keys, e-mail addresses, phone and card numbers end up in logs/gateway.log.
// RequestLoggingMiddleware calls Redact() on every line before writing it.
// ─────────────────────────────────────────────────────────────────────────────
public static class LogRedaction
{
    public static string Redact(string line)
    {
        return line;
    }
}
