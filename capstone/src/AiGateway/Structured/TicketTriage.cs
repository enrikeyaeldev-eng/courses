using System.Text.Json.Serialization;

namespace AiGateway.Structured;

[JsonConverter(typeof(JsonStringEnumConverter<TicketCategory>))]
public enum TicketCategory { Billing, Technical, Account, Other }

[JsonConverter(typeof(JsonStringEnumConverter<TicketPriority>))]
public enum TicketPriority { Low, Medium, High, Urgent }

/// <summary>The structured result of triaging a support message (Module 03).</summary>
public sealed record TicketTriage
{
    public TicketCategory Category { get; init; }
    public TicketPriority Priority { get; init; }
    public string Summary { get; init; } = "";
    /// <summary>"es" or "en".</summary>
    public string Language { get; init; } = "";
    public bool RequiresHuman { get; init; }

    /// <summary>Business rules the JSON schema cannot express. Returns a list of problems (empty = valid).</summary>
    public static IReadOnlyList<string> Validate(TicketTriage t)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(t.Summary)) errors.Add("summary must not be empty");
        else if (t.Summary.Length > 200) errors.Add("summary must be at most 200 characters");
        if (t.Language is not ("es" or "en")) errors.Add("language must be \"es\" or \"en\"");
        return errors;
    }
}
