using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Options;

namespace Gateway;

/// <summary>
/// Minimal Qdrant client over its REST API (https://qdrant.tech/documentation/).
/// Embeddings come from <see cref="HashingEmbedder"/> so RAG works with no model at all.
/// </summary>
public sealed class VectorStore(IHttpClientFactory httpFactory, IOptionsMonitor<VectorStoreOptions> options)
{
    public bool Enabled => !string.IsNullOrWhiteSpace(options.CurrentValue.Url);

    private HttpClient Client => httpFactory.CreateClient("qdrant");
    private string Collection => options.CurrentValue.Collection;
    private int Dimensions => options.CurrentValue.Dimensions;

    public async Task<string?> CheckAsync(CancellationToken ct)
    {
        try
        {
            using var resp = await Client.GetAsync("/readyz", ct);
            return resp.IsSuccessStatusCode ? null : $"qdrant returned {(int)resp.StatusCode}";
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return $"qdrant unreachable: {ex.Message}";
        }
    }

    private async Task EnsureCollectionAsync(CancellationToken ct)
    {
        using var get = await Client.GetAsync($"/collections/{Collection}", ct);
        if (get.IsSuccessStatusCode) return;
        using var put = await Client.PutAsJsonAsync($"/collections/{Collection}",
            new { vectors = new { size = Dimensions, distance = "Cosine" } }, ct);
        put.EnsureSuccessStatusCode();
    }

    public async Task UpsertAsync(IEnumerable<RagDocument> docs, CancellationToken ct)
    {
        await EnsureCollectionAsync(ct);
        var points = docs.Select(d => new
        {
            id = PointId(d.Id),
            vector = HashingEmbedder.Embed(d.Text, Dimensions),
            payload = new { doc_id = d.Id, text = d.Text }
        });
        using var resp = await Client.PutAsJsonAsync($"/collections/{Collection}/points?wait=true", new { points }, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<List<RagMatch>> QueryAsync(string query, int topK, CancellationToken ct)
    {
        await EnsureCollectionAsync(ct);
        var body = new { query = HashingEmbedder.Embed(query, Dimensions), limit = topK, with_payload = true };
        using var resp = await Client.PostAsJsonAsync($"/collections/{Collection}/points/query", body, ct);
        resp.EnsureSuccessStatusCode();
        var json = await resp.Content.ReadFromJsonAsync<JsonObject>(ct);
        var points = json?["result"]?["points"]?.AsArray() ?? [];
        return points.Select(p => new RagMatch(
            p!["payload"]?["doc_id"]?.GetValue<string>() ?? "",
            p["payload"]?["text"]?.GetValue<string>() ?? "",
            p["score"]?.GetValue<double>() ?? 0)).ToList();
    }

    /// <summary>Qdrant point ids must be integers or UUIDs; derive a stable UUID from the document id.</summary>
    internal static string PointId(string docId) =>
        new Guid(MD5.HashData(Encoding.UTF8.GetBytes(docId))).ToString();
}

/// <summary>
/// Deterministic "feature hashing" embedding: each lowercase word adds +1/-1 to a hashed bucket.
/// It is not semantic, but documents sharing words score higher — enough to exercise a real vector DB.
/// </summary>
public static class HashingEmbedder
{
    public static float[] Embed(string text, int dims)
    {
        var v = new float[dims];
        foreach (var word in text.ToLowerInvariant().Split(Separators, StringSplitOptions.RemoveEmptyEntries))
        {
            var h = Fnv1a(word);
            v[(int)(h % (uint)dims)] += (h & 0x80000000) == 0 ? 1f : -1f;
        }
        var norm = MathF.Sqrt(v.Sum(x => x * x));
        if (norm > 0) for (var i = 0; i < dims; i++) v[i] /= norm;
        else v[0] = 1f; // Qdrant rejects all-zero vectors for cosine distance
        return v;
    }

    private static readonly char[] Separators = [' ', '\t', '\n', '\r', '.', ',', ';', ':', '!', '?', '"', '\'', '(', ')'];

    private static uint Fnv1a(string s)
    {
        var hash = 2166136261u;
        foreach (var c in s) { hash ^= c; hash *= 16777619u; }
        return hash;
    }
}
