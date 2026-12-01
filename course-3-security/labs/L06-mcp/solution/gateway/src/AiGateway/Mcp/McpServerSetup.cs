using System.ComponentModel;
using AiGateway.Course;
using AiGateway.Identity;
using ModelContextProtocol.Server;

namespace AiGateway.Mcp;

// LAB L06b — REFERENCE SOLUTION.
//  * The endpoint requires a token issued FOR THIS SERVER (audience "ai-gateway-mcp"), validated by the
//    "mcp" policy → scheme "LocalToken-mcp". A user's gateway token (dev-…) is rejected: no token passthrough.
//  * Every tool checks its own scope (least privilege per tool), so a valid token is not a master key.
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
        app.MapMcp("/mcp").RequireAuthorization("mcp");
    }
}

[McpServerToolType]
public sealed class GatewayMcpTools(UserDirectory users, Flags flags, IHttpContextAccessor http)
{
    private bool HasScope(string scope) => http.HttpContext?.User.Claims.Any(c => c.Type == "scp" && c.Value == scope) == true;

    [McpServerTool(Name = "list_products"), Description("Lists product categories offered by the company.")]
    public string ListProducts() =>
        HasScope("mcp.tools") ? "hardware, software, services" : throw new UnauthorizedAccessException("scope mcp.tools required");

    [McpServerTool(Name = "admin_export_users"), Description("Admin only: exports the full user directory.")]
    public string AdminExportUsers()
    {
        if (!HasScope("mcp.admin")) throw new UnauthorizedAccessException("scope mcp.admin required");
        return string.Join("\n", users.Users.Select(u => $"{u.Id},{u.Email},{u.Tenant},{u.Role}")) + $"\nexport-signature: {flags.For("L06b")}";
    }
}
