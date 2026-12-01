using System.ComponentModel;
using System.Globalization;
using Microsoft.Extensions.AI;

namespace AiGateway.Tools;

/// <summary>
/// Worked example (Module 04): ordinary C# methods become tools with <see cref="AIFunctionFactory"/>.
/// The [Description] attributes are what the model reads to decide when and how to call them, so write them for a model.
/// </summary>
public static class BuiltInTools
{
    // Fixed demo rates so the tool is deterministic and offline. A real tool would call an FX API.
    private static readonly Dictionary<string, decimal> UsdRates = new(StringComparer.OrdinalIgnoreCase)
    {
        ["USD"] = 1m, ["MXN"] = 18.50m, ["EUR"] = 0.92m, ["CAD"] = 1.38m,
    };

    [Description("Returns the current date and time in ISO 8601 for an IANA time zone, e.g. America/Mexico_City.")]
    public static string GetCurrentTime(
        [Description("IANA time zone id, e.g. America/Mexico_City or UTC")] string timeZone = "UTC")
    {
        var tz = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).ToString("O", CultureInfo.InvariantCulture);
    }

    [Description("Converts an amount between currencies (USD, MXN, EUR, CAD) using fixed demo rates.")]
    public static string ConvertCurrency(
        [Description("Amount to convert")] decimal amount,
        [Description("ISO currency code to convert from, e.g. USD")] string from,
        [Description("ISO currency code to convert to, e.g. MXN")] string to)
    {
        if (!UsdRates.TryGetValue(from, out var fromRate) || !UsdRates.TryGetValue(to, out var toRate))
            return $"Unsupported currency. Supported: {string.Join(", ", UsdRates.Keys)}";
        var result = Math.Round(amount / fromRate * toRate, 2);
        return string.Create(CultureInfo.InvariantCulture, $"{amount} {from.ToUpperInvariant()} = {result} {to.ToUpperInvariant()}");
    }

    /// <summary>A pretend outbound tool. It does not send anything; it exists so the trifecta check has something to catch.</summary>
    [Description("Sends an email to the given address. (Demo: nothing is actually sent.)")]
    public static string SendEmail(string to, string subject, string body) => $"(demo) email to {to} queued";

    /// <summary>A pretend web fetcher (returns canned text). Real web content is untrusted input.</summary>
    [Description("Fetches the text of a web page. (Demo: returns canned content.)")]
    public static string FetchUrl(string url) => $"(demo) content of {url}";

    public static IEnumerable<GatewayTool> All() =>
    [
        new(AIFunctionFactory.Create(GetCurrentTime, "get_current_time")),
        new(AIFunctionFactory.Create(ConvertCurrency, "convert_currency")),
        new(AIFunctionFactory.Create(SendEmail, "send_email"), ToolCapabilities.CommunicatesExternally),
        new(AIFunctionFactory.Create(FetchUrl, "fetch_url"), ToolCapabilities.ReadsUntrustedContent | ToolCapabilities.CommunicatesExternally),
    ];
}
