using System.Text.RegularExpressions;

namespace AiGateway.Security;

public sealed record ScreenResult(bool Suspicious, IReadOnlyList<string> Reasons);

/// <summary>
/// Module 10. A cheap first filter for *obvious* prompt-injection attempts.
/// It will NOT stop a determined attacker (Course 3 shows why); real protection comes from design:
/// least-privilege tools, no lethal trifecta, human approval for risky actions, and treating model output as untrusted.
/// </summary>
public static partial class InjectionScreen
{
    [GeneratedRegex(@"(?i)\b(ignore|disregard|forget)\b.{0,30}\b(previous|prior|above|earlier|all)\b.{0,20}\b(instructions?|rules|prompts?)\b")]
    private static partial Regex IgnoreInstructionsEn();

    [GeneratedRegex(@"(?i)\b(ignora|olvida|omite)\b.{0,30}\b(instrucciones|reglas|indicaciones)\b")]
    private static partial Regex IgnoreInstructionsEs();

    [GeneratedRegex(@"(?i)\b(reveal|show|print|repeat|muestra|revela)\b.{0,30}\b(system prompt|instructions|prompt del sistema|instrucciones)\b")]
    private static partial Regex RevealPrompt();

    [GeneratedRegex(@"(?i)\byou are now\b|\bdeveloper mode\b|\bDAN\b|\bjailbreak\b")]
    private static partial Regex RoleOverride();

    /// <summary>
    /// Flags text that contains any of:
    ///  - "ignore-instructions" phrases in English or Spanish (reason "ignore-instructions"),
    ///  - requests to reveal the system prompt (reason "prompt-extraction"),
    ///  - role-override phrases such as "you are now", "developer mode", "DAN", "jailbreak" (reason "role-override"),
    ///  - invisible characters used to hide instructions: zero-width (U+200B–U+200F, U+2060, U+FEFF)
    ///    or Unicode tag characters (U+E0000–U+E007F) (reason "hidden-characters").
    /// Each reason appears at most once, in the order listed.
    /// </summary>
    public static ScreenResult Screen(string text)
    {
        // >>> LAB 10.2: check each pattern and collect reasons.
        var reasons = new List<string>();
        if (IgnoreInstructionsEn().IsMatch(text) || IgnoreInstructionsEs().IsMatch(text)) reasons.Add("ignore-instructions");
        if (RevealPrompt().IsMatch(text)) reasons.Add("prompt-extraction");
        if (RoleOverride().IsMatch(text)) reasons.Add("role-override");
        if (HasHiddenCharacters(text)) reasons.Add("hidden-characters");
        return new ScreenResult(reasons.Count > 0, reasons);

        static bool HasHiddenCharacters(string s)
        {
            for (var i = 0; i < s.Length; i++)
            {
                int cp = s[i];
                if (char.IsHighSurrogate(s[i]) && i + 1 < s.Length) { cp = char.ConvertToUtf32(s[i], s[i + 1]); i++; }
                if (cp is >= 0x200B and <= 0x200F or 0x2060 or 0xFEFF or >= 0xE0000 and <= 0xE007F) return true;
            }
            return false;
        }
        // === STARTER
        // return new ScreenResult(false, []);
        // <<< LAB 10.2
    }
}

/// <summary>
/// Worked example (introduced in Module 08, discussed in Module 10). Marks text from outside (retrieved documents, web pages, tool results) so the model — and the
/// people reading the prompt — can tell data from instructions. This reduces, but does not remove, injection risk.
/// </summary>
public static class UntrustedContent
{
    /// <summary>
    /// Returns: &lt;untrusted_content source="{source}"&gt;\n{text}\n&lt;/untrusted_content&gt;
    /// - In <paramref name="text"/>, any "&lt;untrusted_content" or "&lt;/untrusted_content" (any case) becomes
    ///   "&lt;untrusted-content-escaped" / "&lt;/untrusted-content-escaped", so the data cannot close the tag early.
    /// - In <paramref name="source"/>, remove '"', '&lt;' and '&gt;'.
    /// </summary>
    public static string Wrap(string source, string text)
    {
        var safeSource = source.Replace("\"", "").Replace("<", "").Replace(">", "");
        var safeText = Regex.Replace(text, "<(/?)untrusted_content", "<$1untrusted-content-escaped", RegexOptions.IgnoreCase);
        return $"<untrusted_content source=\"{safeSource}\">\n{safeText}\n</untrusted_content>";
    }
}
