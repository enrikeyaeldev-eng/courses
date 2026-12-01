using System.Text.RegularExpressions;

namespace AiGateway.Prompts;

public sealed class MissingPromptVariableException(string name)
    : Exception($"Prompt variable '{name}' has no value.");

/// <summary>
/// Module 03. Prompts are code: keep them in files under version control, review them, and test them.
/// Templates use <c>{{name}}</c> placeholders (spaces inside the braces are allowed: <c>{{ name }}</c>).
/// </summary>
public static partial class PromptTemplate
{
    [GeneratedRegex(@"\{\{\s*([A-Za-z_][A-Za-z0-9_]*)\s*\}\}")]
    private static partial Regex Placeholder();

    /// <summary>
    /// Replaces every placeholder with its value (variable names are case-sensitive).
    /// A placeholder without a value → <see cref="MissingPromptVariableException"/>. Extra values are ignored.
    /// Values are inserted as-is (no recursive expansion: a value containing "{{x}}" stays literal).
    /// </summary>
    public static string Render(string template, IReadOnlyDictionary<string, string> values)
    {
        // >>> LAB 03.1: use Placeholder().Replace with a MatchEvaluator.
        return Placeholder().Replace(template, m =>
        {
            var name = m.Groups[1].Value;
            return values.TryGetValue(name, out var v) ? v : throw new MissingPromptVariableException(name);
        });
        // <<< LAB 03.1
    }

    /// <summary>Loads a template from the Prompts folder next to the app. Provided.</summary>
    public static string Load(string name)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Prompts", name);
        return File.ReadAllText(path);
    }
}
