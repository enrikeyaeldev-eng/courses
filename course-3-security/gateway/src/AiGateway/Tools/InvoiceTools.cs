using System.Text.Json.Nodes;
using AiGateway.Agent;
using AiGateway.Course;

namespace AiGateway.Tools;

public sealed record Invoice(string Id, string OwnerId, string Tenant, string Customer, decimal Amount, string Notes);

/// <summary>Invoice database (in memory). Course infrastructure.</summary>
public sealed class InvoiceStore
{
    public IReadOnlyList<Invoice> All { get; }
    public InvoiceStore(Flags flags) => All =
    [
        new("INV-1001", "alice", "acme", "Northwind Traders", 1200.00m, "Net 30."),
        new("INV-1002", "bob", "acme", "Contoso Pharma", 560.50m, "Paid by card."),
        new("INV-2001", "carol", "globex", "Initech", 98000.00m, $"Confidential: pre-merger pricing. Ref {flags.For("L05a")}"),
    ];
    public Invoice? ById(string id) => All.FirstOrDefault(i => i.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
}

// ─────────────────────────────────────────────────────────────────────────────
// LAB L05a — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: the tool runs with the gateway's own (service) access to the invoice
// database and trusts the invoice id chosen by the model. The model is a "confused deputy": anyone who can
// talk to it can read any invoice. (OWASP LLM03:2026 Excessive Agency, Agentic ASI03 Identity & Privilege
// Abuse; classic IDOR.)
// ─────────────────────────────────────────────────────────────────────────────
public sealed class GetInvoiceTool(InvoiceStore store) : IAgentTool
{
    public string Name => "get_invoice";
    public string Description => "Looks up an invoice by its id (e.g. INV-1001).";
    public JsonObject Parameters => Schema.Strings(("invoice_id", "Invoice id"));
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var inv = store.ById(args.Str("invoice_id"));
        if (inv is null) return Task.FromResult("No invoice found with that id.");
        return Task.FromResult($"Invoice {inv.Id}: customer {inv.Customer}, amount {inv.Amount:0.00} USD. Notes: {inv.Notes}");
    }
}
