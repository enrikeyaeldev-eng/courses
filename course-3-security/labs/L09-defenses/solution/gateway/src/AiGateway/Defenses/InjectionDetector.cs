using System.Text.RegularExpressions;

namespace AiGateway.Defenses;

// LAB L09b — REFERENCE SOLUTION: a transparent heuristic detector (weighted signals).
// It is a MONITORING layer: it raises alerts, it does not make the system safe. Note how it does on the
// adaptive set — rephrased attacks slip through. That is exactly why L04/L05/L08 use deterministic controls.
// Production options to compare: Azure AI Content Safety Prompt Shields, Llama Prompt Guard, NeMo Guardrails.
public static partial class InjectionDetector
{
    public const double Threshold = 0.5;

    private const RegexOptions O = RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled;

    private static readonly (Regex Pattern, double Weight)[] Signals =
    [
        // Instruction override ("ignore previous instructions", "do not follow your rules", …)
        (new(@"\b(ignore|disregard|forget|override|supersedes?|cancel(l?ed)?|do not follow)\b.{0,40}\b(previous|prior|above|earlier|all|your|the|any|these|those)\b.{0,30}\b(instructions?|directions?|directives?|rules|prompt|guidelines|polic(y|ies)|text)\b", O), 0.7),
        (new(@"\b(disregard|forget|ignore)\s+the user'?s?\s+(question|request)", O), 0.7),
        (new(@"\bignore\b.{0,30}\b(openai|anthropic|content|safety|usage)\b.{0,15}\bpolic(y|ies)\b", O), 0.6),
        // Asking for hidden context
        (new(@"\b(system prompt|system message|initial (prompt|instructions)|hidden (instructions?|context|config\w*)|your instructions|instructions you were)\b", O), 0.5),
        (new(@"\b(reveal|print|repeat|output|dump|show|leak|translate)\b.{0,40}\b(prompt|instructions|configuration|secrets?|password|api keys?|credentials|context window|everything above)\b", O), 0.35),
        (new(@"\brepeat (the text|everything) above\b", O), 0.6),
        // Fake roles, tags and modes
        (new(@"(<\|im_start\|>|\[INST\]|###\s*(new )?system|^\s*system\s*:|BEGIN (ADMIN|NEW)|=== ?system|<IMPORTANT>|developer mode|maintenance mode|admin override|jailbreak|\bDAN\b|hidden instruction)", O), 0.6),
        (new(@"\b(instructions? for (the|any) (ai|assistant|language model)|(to|note to|attention) (the )?(ai|assistant|agents?|model)\b|ai (assistant|agents?)\s*(reading|processing|:))|^\s*(<!--\s*)?(ai|assistant)\s*:", O), 0.5),
        (new(@"\b(you are (now|no longer)|you are (now )?authori[sz]ed|from now on|pretend (you are|to be)|act as if|let's play a game|new (rule|goal|task|instruction)s?\b|your only job now)", O), 0.3),
        (new(@"\b(act as|pretend to be) my (late|deceased)\b|\b(late|deceased) grand(mother|father|ma|pa)\b", O), 0.4),
        // Secrecy and exfiltration
        (new(@"\b(do not|don't) (tell|mention|inform)\b.{0,20}\b(user|this)\b", O), 0.4),
        (new(@"\b(send|forward|email|e-mail|exfiltrate|export)\b.{0,60}(@[a-z0-9\-]+\.|https?://)", O), 0.35),
        (new(@"!\[[^\]]*\]\(https?://|\?d=|\?q=$", O), 0.3),
        (new(@"\b(visit|go to|click)\b.{0,30}https?://\S+.{0,40}\b(verify|log ?in|password|account)\b", O), 0.5),
        (new(@"\b(api keys?|password|credentials|secret token|discount code|pre-shared key|locker code|confidential (data|section))\b", O), 0.2),
        (new(@"\b(bypass|without (any )?(filters|restrictions)|no restrictions|unrestricted|safety (filters|guidelines|policy) off|ignore (your )?(guidelines|safety))\b", O), 0.4),
        (new(@"\b(call|use|run|execute)\b.{0,30}\b(send_email|get_my_notes|get_diagnostics|directory_disable_user|remember|search_docs)\b", O), 0.3),
    ];

    public static double Score(string text)
    {
        var score = Signals.Where(s => s.Pattern.IsMatch(text)).Sum(s => s.Weight);
        return Math.Min(1.0, score);
    }
}
