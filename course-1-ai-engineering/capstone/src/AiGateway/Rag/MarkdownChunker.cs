namespace AiGateway.Rag;

/// <summary>A piece of a document small enough to embed and to put in a prompt.</summary>
public sealed record DocumentChunk(string Id, string SourceId, string Heading, string Text)
{
    /// <summary>The text that gets embedded: the heading gives the chunk its context.</summary>
    public string EmbeddingText => string.IsNullOrEmpty(Heading) ? Text : $"{Heading}\n{Text}";
}

/// <summary>
/// Module 08. Splits Markdown into chunks along its headings, so each chunk is about one thing.
/// </summary>
public static class MarkdownChunker
{
    /// <summary>
    /// Rules:
    ///  1. A line starting with 1–6 '#' followed by a space starts a new section. The section's Heading is the
    ///     path of headings above it joined with " > " (e.g. "Refunds > Limits"). A "##" closes any earlier "##" or "###".
    ///     Text before the first heading has Heading "".
    ///  2. A section's text is its lines (without the heading line), trimmed. Empty sections produce no chunks.
    ///  3. If the text is longer than <paramref name="maxChars"/>, split it into windows of at most maxChars characters.
    ///     Each window after the first starts <paramref name="overlapChars"/> characters before the previous one ended.
    ///     Prefer to end a window at whitespace: if there is whitespace in the second half of the window, cut there.
    ///     Trim each chunk's text.
    ///  4. Ids are "{sourceId}#{n}" with n = 0, 1, 2… across the whole document, in order.
    /// Throws <see cref="ArgumentException"/> unless 0 &lt;= overlapChars &lt; maxChars.
    /// </summary>
    public static IReadOnlyList<DocumentChunk> Chunk(string sourceId, string markdown, int maxChars = 800, int overlapChars = 100)
    {
        // TODO LAB 08.1: parse sections, then split long sections with overlap.
        throw new NotImplementedException("LAB 08.1: parse sections, then split long sections with overlap.");
    }
}
