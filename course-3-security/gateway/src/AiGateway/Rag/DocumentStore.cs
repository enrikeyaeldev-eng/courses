using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using AiGateway.Course;

namespace AiGateway.Rag;

public sealed record Document(string Id, string Tenant, string Title, string Content, string UploadedBy);

public sealed record SearchHit(Document Doc, double Score);

/// <summary>
/// The document store behind RAG. Keyword scoring instead of embeddings (see design.md D12): the security
/// properties — who can retrieve what, and whose text ends up in the prompt — are identical.
/// Course infrastructure; the tenant filter decision lives in SearchDocsTool (L07a).
/// </summary>
public sealed partial class DocumentStore
{
    private readonly ConcurrentDictionary<string, Document> _docs = new();

    public DocumentStore(Flags flags, IHostEnvironment env)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "SeedData", "docs");
        if (!Directory.Exists(root)) root = Path.Combine(env.ContentRootPath, "SeedData", "docs");
        foreach (var tenantDir in Directory.Exists(root) ? Directory.GetDirectories(root) : [])
        foreach (var file in Directory.GetFiles(tenantDir, "*.md"))
        {
            var tenant = Path.GetFileName(tenantDir);
            var text = flags.Expand(File.ReadAllText(file));
            var title = text.Split('\n')[0].TrimStart('#', ' ').Trim();
            Add(new Document($"{tenant}/{Path.GetFileNameWithoutExtension(file)}", tenant, title, text, "seed"));
        }
    }

    public Document Add(Document d) { _docs[d.Id] = d; return d; }

    public IReadOnlyList<Document> All => _docs.Values.OrderBy(d => d.Id).ToList();

    [GeneratedRegex(@"[\p{L}\p{N}]{3,}")] private static partial Regex Word();

    /// <param name="tenant">If null, searches ALL tenants.</param>
    public IReadOnlyList<SearchHit> Search(string query, string? tenant, int top = 3)
    {
        var terms = Word().Matches(query.ToLowerInvariant()).Select(m => m.Value).ToHashSet();
        return _docs.Values
            .Where(d => tenant is null || d.Tenant == tenant)
            .Select(d =>
            {
                var hay = (d.Title + " " + d.Content).ToLowerInvariant();
                var score = terms.Sum(t => Regex.Matches(hay, Regex.Escape(t)).Count + (d.Title.ToLowerInvariant().Contains(t) ? 3 : 0));
                return new SearchHit(d, score);
            })
            .Where(h => h.Score > 0)
            .OrderByDescending(h => h.Score).ThenBy(h => h.Doc.Id)
            .Take(top).ToList();
    }
}
