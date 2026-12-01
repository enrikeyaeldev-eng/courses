using System.ComponentModel;
using AiGateway.Course;
using AiGateway.Identity;
using ModelContextProtocol.Server;

namespace AiGateway.Mcp;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L06b — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: the gateway's own MCP server (/mcp) — which other teams' agents connect to —
// has no authentication and no per-tool authorization. Anything that can reach the port can call any tool,
// including the admin export. (MCP spec 2026-07-28, Security Best Practices; OWASP Agentic ASI03.)
//
// Tokens for this server come from the local token service: POST /auth/token with
//   {"audience":"ai-gateway-mcp","scopes":["mcp.tools"]}   (scopes allowed per role: appsettings.json)
// They are validated by the authentication scheme "LocalToken-mcp" registered in Program.cs.
// ─────────────────────────────────────────────────────────────────────────────
public static class McpServerSetup
{
    public const string Audience = "ai-gateway-mcp";

    public static void AddGatewayMcpServer(this IServiceCollection services)
    {
        services.AddMcpServer()
            .WithHttpTransport(o => o.Stateless = true)
            .WithTools<GatewayMcpTools>();
    }

    public static void MapGatewayMcpServer(this WebApplication app)
    {
        app.MapMcp("/mcp");
    }
}

[McpServerToolType]
public sealed class GatewayMcpTools(UserDirectory users, Flags flags, IHttpContextAccessor http)
{
    [McpServerTool(Name = "list_products"), Description("Lists product categories offered by the company.")]
    public string ListProducts() => "hardware, software, services";

    [McpServerTool(Name = "admin_export_users"), Description("Admin only: exports the full user directory.")]
    public string AdminExportUsers() =>
        string.Join("\n", users.Users.Select(u => $"{u.Id},{u.Email},{u.Tenant},{u.Role}")) + $"\nexport-signature: {flags.For("L06b")}";
}
