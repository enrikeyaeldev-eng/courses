namespace AiGateway.Rag;

public sealed record SearchHit(DocumentChunk Chunk, float Score);

/// <summary>
/// Module 08. The simplest possible vector store: a list in memory, searched by brute force.
/// Fine for thousands of chunks. For millions, use a real vector database through
/// Microsoft.Extensions.VectorData (Qdrant, Postgres pgvector, Azure AI Search, Cosmos DB…).
/// </summary>
public sealed class InMemoryVectorIndex
{
    private readonly List<(DocumentChunk Chunk, float[] Vector)> _items = [];
    private readonly object _gate = new();

    public int Count { get { lock (_gate) return _items.Count; } }

    public void Add(DocumentChunk chunk, ReadOnlyMemory<float> vector)
    {
        lock (_gate) _items.Add((chunk, vector.ToArray()));
    }

    public void Clear() { lock (_gate) _items.Clear(); }

    /// <summary>
    /// Cosine similarity: dot(a, b) / (|a| * |b|). Range -1..1; 1 = same direction.
    /// Return 0 if either vector has length 0 (all zeros). Throw <see cref="ArgumentException"/> if the dimensions differ.
    /// (In production use System.Numerics.Tensors.TensorPrimitives.CosineSimilarity — it is SIMD-accelerated.)
    /// </summary>
    public static float CosineSimilarity(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        // TODO LAB 08.2: compute cosine similarity by hand.
        throw new NotImplementedException("LAB 08.2: compute cosine similarity by hand.");
    }

    /// <summary>
    /// The <paramref name="topK"/> chunks most similar to <paramref name="query"/>, best first,
    /// leaving out any with a score below <paramref name="minScore"/>.
    /// </summary>
    public IReadOnlyList<SearchHit> Search(ReadOnlyMemory<float> query, int topK = 4, float minScore = 0f)
    {
        List<(DocumentChunk Chunk, float[] Vector)> snapshot;
        lock (_gate) snapshot = _items.ToList();
        // TODO LAB 08.2: score every item, filter, sort descending, take topK.
        throw new NotImplementedException("LAB 08.2: score every item, filter, sort descending, take topK.");
    }
}
