using System.Text.RegularExpressions;

namespace AiGateway.Security;

public sealed record RedactionResult(string Text, int Redactions);

/// <summary>
/// Module 10. Removes personal data before a prompt leaves the gateway for a third-party model provider.
/// Regexes catch the obvious formats; they are a safety net, not a guarantee (names and addresses get through).
/// </summary>
public static partial class PiiRedactor
{
    [GeneratedRegex(@"[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}")] private static partial Regex Email();
    // Mexican CURP: 4 letters, 6 digits (birth date), H/M, 5 letters, 1 letter-or-digit, 1 digit.
    [GeneratedRegex(@"\b[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d\b")] private static partial Regex Curp();
    // 13–19 digits, optionally separated by single spaces or dashes.
    [GeneratedRegex(@"\b\d(?:[ -]?\d){12,18}\b")] private static partial Regex CardCandidate();
    // Phone: optional +52 (or +1), then 10 digits in groups separated by spaces, dots or dashes.
    [GeneratedRegex(@"(?<!\d)(?:\+?(?:52|1)[ .-]?)?(?:\(?\d{2,3}\)?[ .-]?)\d{3,4}[ .-]?\d{4}(?!\d)")] private static partial Regex Phone();

    /// <summary>
    /// Replaces, in this order (order matters: card numbers would otherwise look like phone numbers):
    ///  1. emails → "[EMAIL]"
    ///  2. CURPs → "[CURP]"
    ///  3. card numbers → "[CARD]", but only candidates that pass the Luhn checksum (<see cref="PassesLuhn"/>)
    ///  4. phone numbers → "[PHONE]"
    /// Returns the new text and how many replacements were made.
    /// </summary>
    public static RedactionResult Redact(string text)
    {
        // >>> LAB 10.1: apply the four patterns in order and count replacements.
        var count = 0;
        text = Email().Replace(text, _ => { count++; return "[EMAIL]"; });
        text = Curp().Replace(text, _ => { count++; return "[CURP]"; });
        text = CardCandidate().Replace(text, m =>
        {
            if (!PassesLuhn(m.Value)) return m.Value;
            count++;
            return "[CARD]";
        });
        text = Phone().Replace(text, _ => { count++; return "[PHONE]"; });
        return new RedactionResult(text, count);
        // === STARTER
        // return new RedactionResult(text, 0); // ⚠ personal data goes straight to the provider
        // <<< LAB 10.1
    }

    /// <summary>
    /// Luhn checksum (used by every card number): ignoring spaces and dashes, from the rightmost digit,
    /// double every second digit (subtract 9 if the result is over 9); the sum must be divisible by 10.
    /// </summary>
    public static bool PassesLuhn(string number)
    {
        // >>> LAB 10.1: implement Luhn.
        var digits = number.Where(char.IsDigit).Select(c => c - '0').ToArray();
        if (digits.Length < 13) return false;
        var sum = 0;
        for (var i = 0; i < digits.Length; i++)
        {
            var d = digits[digits.Length - 1 - i];
            if (i % 2 == 1)
            {
                d *= 2;
                if (d > 9) d -= 9;
            }
            sum += d;
        }
        return sum % 10 == 0;
        // <<< LAB 10.1
    }
}
