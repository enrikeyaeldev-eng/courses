using AiGateway.Configuration;
using AiGateway.Providers;
using Microsoft.Extensions.Options;

namespace AiGateway.Tests.Lab02;

[Trait("Lab", "02"), Trait("Step", "02.2")]
public class ModelRouterTests
{
    private static ModelRouter Router()
    {
        var o = new GatewayOptions();
        o.Providers["local"] = new ProviderOptions { Model = "qwen3:1.7b" };
        o.Providers["small"] = new ProviderOptions { Model = "qwen3:0.6b" };
        o.Routes["default"] = ["local"];
        o.Routes["fast"] = ["small", "missing", "local"];
        o.Routes["broken"] = ["missing"];
        return new ModelRouter(new StaticOptionsMonitor<GatewayOptions>(o));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Empty_means_default(string? requested) =>
        Assert.Equal(["local"], Router().Resolve(requested).Select(d => d.ProviderName));

    [Fact]
    public void Alias_returns_providers_in_order_skipping_unknown_ones() =>
        Assert.Equal(["small", "local"], Router().Resolve("fast").Select(d => d.ProviderName));

    [Fact]
    public void Alias_lookup_is_case_insensitive() =>
        Assert.Equal(["small", "local"], Router().Resolve("FAST").Select(d => d.ProviderName));

    [Fact]
    public void Provider_name_can_be_used_directly()
    {
        var d = Assert.Single(Router().Resolve("small"));
        Assert.Equal("qwen3:0.6b", d.Options.Model);
    }

    [Theory]
    [InlineData("gpt-99")]
    [InlineData("broken")]
    public void Unknown_or_empty_routes_throw(string requested) =>
        Assert.Throws<UnknownModelException>(() => Router().Resolve(requested));
}

/// <summary>Test helper: an IOptionsMonitor that always returns the same value.</summary>
public sealed class StaticOptionsMonitor<T>(T value) : IOptionsMonitor<T>
{
    public T CurrentValue => value;
    public T Get(string? name) => value;
    public IDisposable? OnChange(Action<T, string?> listener) => null;
}
