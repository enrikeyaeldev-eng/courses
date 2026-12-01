using AiGateway.Prompts;

namespace AiGateway.Tests.Lab03;

[Trait("Lab", "03"), Trait("Step", "03.1")]
public class PromptTemplateTests
{
    [Fact]
    public void Replaces_placeholders_including_ones_with_spaces() =>
        Assert.Equal("Hi Ana, limit 5 MXN",
            PromptTemplate.Render("Hi {{name}}, limit {{ limit }} MXN", new Dictionary<string, string> { ["name"] = "Ana", ["limit"] = "5" }));

    [Fact]
    public void Missing_value_throws() =>
        Assert.Throws<MissingPromptVariableException>(() => PromptTemplate.Render("{{a}} {{b}}", new Dictionary<string, string> { ["a"] = "1" }));

    [Fact]
    public void Values_are_not_expanded_again() =>
        Assert.Equal("{{secret}}", PromptTemplate.Render("{{x}}", new Dictionary<string, string> { ["x"] = "{{secret}}", ["secret"] = "boom" }));

    [Fact]
    public void Extra_values_are_ignored_and_names_are_case_sensitive()
    {
        Assert.Equal("ok", PromptTemplate.Render("ok", new Dictionary<string, string> { ["unused"] = "1" }));
        Assert.Throws<MissingPromptVariableException>(() => PromptTemplate.Render("{{Name}}", new Dictionary<string, string> { ["name"] = "x" }));
    }

    [Fact]
    public void The_shipped_triage_prompt_renders() =>
        Assert.Contains("5,000 MXN", PromptTemplate.Render(PromptTemplate.Load("triage.system.md"), new Dictionary<string, string> { ["refund_limit"] = "5,000 MXN" }));
}
