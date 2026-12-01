using Microsoft.Extensions.AI;

namespace AiGateway.Tools;

/// <summary>
/// What a tool can touch. Used by the "lethal trifecta" check in Module 10:
/// a client that can combine all three is exploitable by prompt injection.
/// </summary>
[Flags]
public enum ToolCapabilities
{
    None = 0,
    /// <summary>Reads data the user or organization would not want public (internal docs, emails, records).</summary>
    ReadsPrivateData = 1,
    /// <summary>Reads text an attacker could control (web pages, emails, third-party MCP servers).</summary>
    ReadsUntrustedContent = 2,
    /// <summary>Can send data out (HTTP requests, email, webhooks).</summary>
    CommunicatesExternally = 4,
}

/// <summary>A tool the gateway can offer to models, plus what it can touch.</summary>
public sealed record GatewayTool(AIFunction Function, ToolCapabilities Capabilities = ToolCapabilities.None)
{
    public string Name => Function.Name;
}
