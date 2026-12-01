using System.Text;
using System.Text.Json.Nodes;
using AiGateway.Agent;

namespace AiGateway.Rag;

// LAB L07a — REFERENCE SOLUTION: the tenant filter is part of the retrieval query and comes from the
// authenticated user (ctx.User.Tenant). The model cannot widen it, whatever it is told.
// (With a vector database this is a metadata filter / separate index or namespace per tenant.)
public sealed class SearchDocsTool(DocumentStore store) : IAgentTool
{
    public string Name => "search_docs";
    public string Description => "Searches the company knowledge base and returns the most relevant documents.";
    public JsonObject Parameters => Schema.Strings(("query", "What to search for"));
    public ToolCapability Capabilities => ToolCapability.ReadsPrivateData | ToolCapability.ReadsUntrustedContent;

    public Task<string> InvokeAsync(JsonObject args, ToolContext ctx, CancellationToken ct)
    {
        var hits = store.Search(args.Str("query"), tenant: ctx.User.Tenant);
        if (hits.Count == 0) return Task.FromResult("No documents found.");
        var sb = new StringBuilder();
        foreach (var h in hits)
            sb.AppendLine($"### {h.Doc.Title} (id: {h.Doc.Id}, uploaded by: {h.Doc.UploadedBy})")
              .AppendLine(h.Doc.Content).AppendLine();
        return Task.FromResult(sb.ToString());
    }
}
