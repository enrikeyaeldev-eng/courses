using System.Text.RegularExpressions;

namespace AiGateway.Observability;

/// <summary>
/// Module 07. Removes secrets from text before it is logged or returned in an error message.
/// Logs leak: they are shipped to third-party tools, kept for months and read by many people.
/// </summary>
public static partial class SecretRedactor
{
    public const string Mask = "***";

    [GeneratedRegex(@"(?i)\bBearer\s+[A-Za-z0-9._~+/=-]+")] private static partial Regex BearerToken();
    [GeneratedRegex(@"\bsk-[A-Za-z0-9_-]{16,}")] private static partial Regex OpenAiStyleKey();
    [GeneratedRegex(@"\b(AKIA|ASIA)[0-9A-Z]{16}\b")] private static partial Regex AwsAccessKeyId();

    /// <summary>
    /// Replaces, in this order:
    ///  1. every known secret value of 8+ characters (e.g. configured API keys) → "***"
    ///     (shorter values are skipped: masking "abc" everywhere would destroy the log line),
    ///  2. "Bearer &lt;token&gt;" → "Bearer ***",
    ///  3. OpenAI-style keys "sk-…" → "sk-***",
    ///  4. AWS access key ids "AKIA…"/"ASIA…" → "AKIA***" / "ASIA***" (keep the 4-letter prefix).
    /// </summary>
    public static string Redact(string text, IEnumerable<string>? knownSecrets = null)
    {
        // >>> LAB 07.2: apply the four replacements.
        if (string.IsNullOrEmpty(text)) return text;
        foreach (var secret in knownSecrets ?? [])
            if (!string.IsNullOrEmpty(secret) && secret.Length >= 8)
                text = text.Replace(secret, Mask, StringComparison.Ordinal);
        text = BearerToken().Replace(text, "Bearer " + Mask);
        text = OpenAiStyleKey().Replace(text, "sk-" + Mask);
        text = AwsAccessKeyId().Replace(text, m => m.Groups[1].Value + Mask);
        return text;
        // === STARTER
        // return text;
        // <<< LAB 07.2
    }
}
