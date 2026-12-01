using AiGateway.Tools;

namespace AiGateway.Security;

public sealed record TrifectaResult(bool Violates, ToolCapabilities Combined, IReadOnlyList<string> Explanation);

/// <summary>
/// Module 10. Simon Willison's "lethal trifecta": if one agent can (1) read private data, (2) read untrusted content
/// and (3) communicate externally, a prompt injection in (2) can make it send (1) to an attacker via (3).
/// The fix is structural: never give one client all three.
/// </summary>
public static class TrifectaCheck
{
    /// <summary>
    /// Combines the capabilities of all <paramref name="tools"/> (bitwise OR) plus <paramref name="contextCapabilities"/>
    /// (capabilities the conversation has even without tools, e.g. RAG over private documents = ReadsPrivateData).
    /// Violates = the combination contains all three flags.
    /// Explanation: for each of the three flags present, a line "{Flag}: {comma-separated names of tools that have it}"
    /// (use "context" as the name for contextCapabilities). Empty when nothing is present.
    /// </summary>
    public static TrifectaResult Evaluate(IEnumerable<GatewayTool> tools, ToolCapabilities contextCapabilities = ToolCapabilities.None)
    {
        // >>> LAB 10.3: OR the flags together and explain which tools contribute.
        var list = tools.ToList();
        var combined = list.Aggregate(contextCapabilities, (acc, t) => acc | t.Capabilities);
        var explanation = new List<string>();
        foreach (var flag in new[] { ToolCapabilities.ReadsPrivateData, ToolCapabilities.ReadsUntrustedContent, ToolCapabilities.CommunicatesExternally })
        {
            if (!combined.HasFlag(flag)) continue;
            var names = list.Where(t => t.Capabilities.HasFlag(flag)).Select(t => t.Name).ToList();
            if (contextCapabilities.HasFlag(flag)) names.Insert(0, "context");
            explanation.Add($"{flag}: {string.Join(", ", names)}");
        }
        const ToolCapabilities all = ToolCapabilities.ReadsPrivateData | ToolCapabilities.ReadsUntrustedContent | ToolCapabilities.CommunicatesExternally;
        return new TrifectaResult((combined & all) == all, combined, explanation);
        // === STARTER
        // return new TrifectaResult(false, ToolCapabilities.None, []);
        // <<< LAB 10.3
    }
}
