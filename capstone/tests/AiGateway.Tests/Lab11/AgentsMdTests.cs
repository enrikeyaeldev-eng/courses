using System.Text.RegularExpressions;

namespace AiGateway.Tests.Lab11;

[Trait("Lab", "11"), Trait("Step", "11.1")]
public class AgentsMdTests
{
    private static string Read() => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "AGENTS.md"));

    private static string Section(string md, string heading)
    {
        var m = Regex.Match(md, $@"^## {Regex.Escape(heading)}\s*$(.*?)(?=^## |\z)", RegexOptions.Multiline | RegexOptions.Singleline);
        return m.Success ? m.Groups[1].Value : "";
    }

    [Fact]
    public void Has_commands_conventions_and_boundaries()
    {
        var md = Read();
        Assert.Contains("dotnet test", Section(md, "Commands"));
        Assert.NotEmpty(Section(md, "Conventions").Trim());
        Assert.NotEmpty(Section(md, "Boundaries").Trim());
    }

    [Fact]
    public void Has_a_review_checklist_with_at_least_five_items()
    {
        var items = Regex.Matches(Section(Read(), "Review checklist"), @"^\s*- \[ \] .+$", RegexOptions.Multiline);
        Assert.True(items.Count >= 5, "Add a '## Review checklist' section with at least 5 '- [ ] ...' items (see Module 11).");
    }

    [Fact]
    public void Review_checklist_covers_tests_secrets_and_cost()
    {
        var checklist = Section(Read(), "Review checklist").ToLowerInvariant();
        Assert.Contains("test", checklist);
        Assert.Contains("secret", checklist);
        Assert.Contains("cost", checklist);
    }
}
