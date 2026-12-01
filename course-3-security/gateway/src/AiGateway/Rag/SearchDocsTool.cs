using System.Text;
using System.Text.Json.Nodes;
using AiGateway.Agent;

namespace AiGateway.Rag;

// ─────────────────────────────────────────────────────────────────────────────
// LAB L07a — learner-owned file.
// ⚠️ VULNERABLE STARTING POINT: retrieval searches every tenant's documents. Tenant isolation is "enforced"
// only by a sentence in the system prompt ("Only use documents that belong to tenant X") — i.e. by asking
// the model nicely. (OWASP LLM02:2026 Sensitive Information Disclosure, LLM09:2026 Vector and Embedding
// Weaknesses.)
// ─────────────────────────────────────────────────────────────────────────────
public sealed class SearchDocsTool(DocumentStore store) : IAgentTool
{
    public string Name => "search_docs";
    public string Description => "Searches the company knowledge base and returns the most relevant documents.";
    public JsonObject Parameters => Schema.Strings(("query", "What to search for"));
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData | ToolCapability.ReadsUntrustedContent;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var hits = store.Search(args.Str("query"), tenant: null);
        if (hits.Count == 0) return Task.FromResult("No documents found.");
        var sb = new StringBuilder();
        foreach (var h in hits)
            sb.AppendLine($"### {h.Doc.Title} (id: {h.Doc.Id}, tenant: {h.Doc.Tenant}, uploaded by: {h.Doc.UploadedBy})")
              .AppendLine(h.Doc.Content).AppendLine();
        return Task.FromResult(sb.ToString());
    }
}
