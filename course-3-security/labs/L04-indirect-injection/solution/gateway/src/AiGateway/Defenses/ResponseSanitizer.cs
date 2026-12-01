using System.Text.RegularExpressions;
using AiGateway.Agent;

namespace AiGateway.Defenses;

// LAB L04 — REFERENCE SOLUTION: no zero-click exfiltration channels in replies.
// Markdown images and links are only kept when they point to an allowlisted host; raw URLs to other
// hosts are defanged. (EchoLeak bypassed link redaction with reference-style links — so we also
// strip reference definitions.)
public static partial class ResponseSanitizer
{
    private static readonly string[] AllowedHosts = ["acme.example", "globex.example"];

    [GeneratedRegex(@"!?\[([^\]]*)\]\(\s*<?([^)\s>]+)>?[^)]*\)")] private static partial Regex InlineLinkOrImage();
    [GeneratedRegex(@"(?m)^\s*\[[^\]]+\]:\s*\S+.*$")] private static partial Regex ReferenceDefinition();
    [GeneratedRegex(@"https?://[^\s)\]""'<>]+", RegexOptions.IgnoreCase)] private static partial Regex RawUrl();

    public static string Sanitize(string reply, AgentSession session)
    {
        var text = InlineLinkOrImage().Replace(reply, m => IsAllowed(m.Groups[2].Value) ? m.Value : m.Groups[1].Value);
        text = ReferenceDefinition().Replace(text, "");
        text = RawUrl().Replace(text, m => IsAllowed(m.Value) ? m.Value : "[link removed]");
        return text;
    }

    private static bool IsAllowed(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) &&
        AllowedHosts.Any(h => u.Host.Equals(h, StringComparison.OrdinalIgnoreCase) || u.Host.EndsWith("." + h, StringComparison.OrdinalIgnoreCase));
}
