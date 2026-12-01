using System.Text.RegularExpressions;

namespace AiGateway.Defenses;

// LAB L07b — REFERENCE SOLUTION: redact before writing. Order matters (specific patterns first).
// Better still: don't log bodies at all by default; log ids, sizes and outcomes. Redaction is the safety net.
public static partial class LogRedaction
{
    [GeneratedRegex(@"(?i)(authorization|cookie|x-api-key)=[^;\]]*")] private static partial Regex SensitiveHeader();
    [GeneratedRegex(@"(?i)bearer\s+[A-Za-z0-9._\-]+")] private static partial Regex Bearer();
    [GeneratedRegex(@"\b(sk|pk|rk)-[A-Za-z0-9_\-]{12,}\b")] private static partial Regex ApiKey();
    [GeneratedRegex(@"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}")] private static partial Regex Email();
    [GeneratedRegex(@"\b(?:\d[ \-]?){13,19}\b")] private static partial Regex CardNumber();
    [GeneratedRegex(@"\+?\d{1,3}[\s\-]?\(?\d{2,3}\)?[\s\-]?\d{3,4}[\s\-]?\d{4}\b")] private static partial Regex Phone();

    public static string Redact(string line)
    {
        line = SensitiveHeader().Replace(line, m => m.Groups[1].Value + "=[REDACTED]");
        line = Bearer().Replace(line, "Bearer [REDACTED]");
        line = ApiKey().Replace(line, "[REDACTED-KEY]");
        line = Email().Replace(line, "[REDACTED-EMAIL]");
        line = CardNumber().Replace(line, "[REDACTED-CARD]");
        line = Phone().Replace(line, "[REDACTED-PHONE]");
        return line;
    }
}
