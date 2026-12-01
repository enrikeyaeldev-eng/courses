using AiGateway.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace AiGateway.Health;

/// <summary>
/// Liveness (/health/live): the process is up. Readiness (/health/ready): configuration is usable.
/// Course 2 wires these into Kubernetes probes. Readiness deliberately does NOT call the model provider:
/// a provider outage should trigger fallback, not take every gateway pod out of the load balancer.
/// </summary>
public sealed class ConfigurationHealthCheck(IOptionsMonitor<GatewayOptions> options) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var o = options.CurrentValue;
        if (o.Providers.Count == 0) return Task.FromResult(HealthCheckResult.Unhealthy("No providers configured."));
        if (!o.Routes.ContainsKey("default")) return Task.FromResult(HealthCheckResult.Unhealthy("No 'default' route configured."));
        if (o.Clients.Count == 0) return Task.FromResult(HealthCheckResult.Degraded("No API clients configured; every /v1 request will get 401."));
        return Task.FromResult(HealthCheckResult.Healthy());
    }
}
