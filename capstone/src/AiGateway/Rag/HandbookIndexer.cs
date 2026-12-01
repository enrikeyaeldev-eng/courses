using AiGateway.Configuration;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;

namespace AiGateway.Rag;

/// <summary>Loads the Markdown handbook, chunks it and embeds it on first use. Provided.</summary>
public sealed class HandbookIndexer(
    IEmbeddingGenerator<string, Embedding<float>> embeddings,
    InMemoryVectorIndex index,
    IOptions<GatewayOptions> options,
    IHostEnvironment env,
    ILogger<HandbookIndexer> logger)
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private bool _loaded;

    public async Task EnsureLoadedAsync(CancellationToken ct = default)
    {
        if (_loaded) return;
        await _gate.WaitAsync(ct);
        try
        {
            if (_loaded) return;
            var rag = options.Value.Rag;
            var dir = ResolveDirectory(rag.HandbookPath);
            var chunks = Directory.EnumerateFiles(dir, "*.md", SearchOption.AllDirectories)
                .OrderBy(f => f, StringComparer.Ordinal)
                .SelectMany(f => MarkdownChunker.Chunk(Path.GetRelativePath(dir, f).Replace('\\', '/'), File.ReadAllText(f), rag.ChunkMaxChars, rag.ChunkOverlapChars))
                .ToList();
            var vectors = await embeddings.GenerateAsync(chunks.Select(c => c.EmbeddingText), cancellationToken: ct);
            for (var i = 0; i < chunks.Count; i++) index.Add(chunks[i], vectors[i].Vector);
            logger.LogInformation("Indexed {Chunks} handbook chunks from {Dir}", chunks.Count, dir);
            _loaded = true;
        }
        finally
        {
            _gate.Release();
        }
    }

    private string ResolveDirectory(string path)
    {
        if (Path.IsPathRooted(path)) return path;
        foreach (var root in new[] { AppContext.BaseDirectory, env.ContentRootPath, Path.Combine(env.ContentRootPath, "..", "..") })
        {
            var candidate = Path.Combine(root, path);
            if (Directory.Exists(candidate)) return candidate;
        }
        throw new DirectoryNotFoundException($"Handbook folder '{path}' not found.");
    }
}
