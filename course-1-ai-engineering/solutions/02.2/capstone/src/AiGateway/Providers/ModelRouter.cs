using AiGateway.Configuration;
using Microsoft.Extensions.Options;

namespace AiGateway.Providers;

/// <summary>One concrete place a request can go: a named provider and its settings.</summary>
public sealed record Deployment(string ProviderName, ProviderOptions Options);

public sealed class UnknownModelException(string model) : Exception($"Unknown model or alias '{model}'.")
{
    public string Model { get; } = model;
}

/// <summary>
/// Module 02 (and used for fallback in Module 06). Clients ask for a *model alias* such as "default" or "fast";
/// the gateway decides which providers serve it. This lets you change providers without changing any client.
/// </summary>
public sealed class ModelRouter(IOptionsMonitor<GatewayOptions> options)
{
    /// <summary>
    /// Returns the ordered list of deployments for <paramref name="requested"/>:
    ///  1. null or empty → treat as "default".
    ///  2. A route alias (Gateway:Routes) → its providers, in order. Skip provider names that do not exist.
    ///  3. Otherwise, a provider name (Gateway:Providers) → just that provider.
    ///  4. Otherwise throw <see cref="UnknownModelException"/> (also if a route resolves to zero providers).
    /// Lookups are case-insensitive.
    /// </summary>
    public IReadOnlyList<Deployment> Resolve(string? requested)
    {
        var o = options.CurrentValue;
        // >>> LAB 02.2: implement the four rules above.
        var name = string.IsNullOrWhiteSpace(requested) ? "default" : requested.Trim();
        var providers = new Dictionary<string, ProviderOptions>(o.Providers, StringComparer.OrdinalIgnoreCase);
        var routes = new Dictionary<string, List<string>>(o.Routes, StringComparer.OrdinalIgnoreCase);

        List<Deployment> result;
        if (routes.TryGetValue(name, out var providerNames))
        {
            result = providerNames
                .Where(providers.ContainsKey)
                .Select(p => new Deployment(p, providers[p]))
                .ToList();
        }
        else if (providers.TryGetValue(name, out var single))
        {
            result = [new Deployment(name, single)];
        }
        else
        {
            result = [];
        }

        if (result.Count == 0) throw new UnknownModelException(name);
        return result;
        // <<< LAB 02.2
    }
}
