using AiGateway.Configuration;
using AiGateway.Tools;

namespace AiGateway.Tests.Lab04;

[Trait("Lab", "04"), Trait("Step", "04.1")]
public class ToolRegistryTests
{
    private static ToolRegistry Registry() => new(BuiltInTools.All());

    [Fact]
    public void Returns_only_allowed_tools_case_insensitively_in_registration_order()
    {
        var client = new ClientOptions { Id = "c", AllowedTools = ["CONVERT_CURRENCY", "get_current_time"] };
        Assert.Equal(["get_current_time", "convert_currency"], Registry().GetToolsFor(client).Select(t => t.Name));
    }

    [Fact]
    public void Empty_allowlist_means_no_tools() =>
        Assert.Empty(Registry().GetToolsFor(new ClientOptions { Id = "c" }));

    [Fact]
    public void Unknown_names_are_ignored() =>
        Assert.Equal(["convert_currency"], Registry().GetToolsFor(new ClientOptions { Id = "c", AllowedTools = ["rm_rf", "convert_currency"] }).Select(t => t.Name));

    [Fact]
    public void Duplicate_registration_is_rejected() =>
        Assert.Throws<InvalidOperationException>(() => Registry().Register(BuiltInTools.All().First()));
}
