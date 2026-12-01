using AiGateway.Configuration;

namespace AiGateway.Tools;

/// <summary>Module 04. Holds every tool the gateway knows, and decides which ones each client may use.</summary>
public sealed class ToolRegistry
{
    private readonly List<GatewayTool> _tools = [];
    private readonly object _gate = new();

    public ToolRegistry(IEnumerable<GatewayTool> tools)
    {
        foreach (var t in tools) Register(t);
    }

    /// <summary>Adds a tool. Names must be unique (case-insensitive).</summary>
    public void Register(GatewayTool tool)
    {
        lock (_gate)
        {
            if (_tools.Any(t => string.Equals(t.Name, tool.Name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"A tool named '{tool.Name}' is already registered.");
            _tools.Add(tool);
        }
    }

    public IReadOnlyList<GatewayTool> All
    {
        get { lock (_gate) return _tools.ToList(); }
    }

    /// <summary>
    /// The tools <paramref name="client"/> may use: those whose name appears in <see cref="ClientOptions.AllowedTools"/>
    /// (case-insensitive), in registration order. Unknown names in the allowlist are ignored.
    /// Default-deny: an empty allowlist means no tools.
    /// </summary>
    public IReadOnlyList<GatewayTool> GetToolsFor(ClientOptions client)
    {
        // >>> LAB 04.1: filter All by the client's allowlist.
        var allowed = new HashSet<string>(client.AllowedTools, StringComparer.OrdinalIgnoreCase);
        return All.Where(t => allowed.Contains(t.Name)).ToList();
        // === STARTER
        // return All; // ⚠ allows every tool for every client
        // <<< LAB 04.1
    }
}
