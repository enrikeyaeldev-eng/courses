using AiGateway.Rag;

namespace AiGateway.Tests.Lab08;

[Trait("Lab", "08"), Trait("Step", "08.2")]
public class VectorIndexTests
{
    [Fact]
    public void Cosine_similarity_basics()
    {
        Assert.Equal(1f, InMemoryVectorIndex.CosineSimilarity([1, 2, 3], [2, 4, 6]), 5);
        Assert.Equal(0f, InMemoryVectorIndex.CosineSimilarity([1, 0], [0, 1]), 5);
        Assert.Equal(-1f, InMemoryVectorIndex.CosineSimilarity([1, 1], [-1, -1]), 5);
        Assert.Equal(0f, InMemoryVectorIndex.CosineSimilarity([0, 0], [1, 1]));
        Assert.Throws<ArgumentException>(() => InMemoryVectorIndex.CosineSimilarity([1, 2], [1, 2, 3]));
    }

    [Fact]
    public void Matches_the_simd_library_implementation()
    {
        var rnd = new Random(42);
        var a = Enumerable.Range(0, 384).Select(_ => (float)rnd.NextDouble() - 0.5f).ToArray();
        var b = Enumerable.Range(0, 384).Select(_ => (float)rnd.NextDouble() - 0.5f).ToArray();
        Assert.Equal(System.Numerics.Tensors.TensorPrimitives.CosineSimilarity(a, b), InMemoryVectorIndex.CosineSimilarity(a, b), 4);
    }

    [Fact]
    public void Search_returns_top_k_best_first_above_threshold()
    {
        var index = new InMemoryVectorIndex();
        DocumentChunk C(string id) => new(id, "s", "", id);
        index.Add(C("same"), new float[] { 1, 0 });
        index.Add(C("close"), new float[] { 0.9f, 0.1f });
        index.Add(C("medium"), new float[] { 0.5f, 0.5f });
        index.Add(C("opposite"), new float[] { -1, 0 });

        var hits = index.Search(new float[] { 1, 0 }, topK: 2);
        Assert.Equal(["same", "close"], hits.Select(h => h.Chunk.Id));
        Assert.True(hits[0].Score >= hits[1].Score);

        Assert.Equal(["same", "close"], index.Search(new float[] { 1, 0 }, topK: 10, minScore: 0.8f).Select(h => h.Chunk.Id));
    }

    [Fact]
    public void Empty_index_returns_nothing() =>
        Assert.Empty(new InMemoryVectorIndex().Search(new float[] { 1, 0 }));
}
