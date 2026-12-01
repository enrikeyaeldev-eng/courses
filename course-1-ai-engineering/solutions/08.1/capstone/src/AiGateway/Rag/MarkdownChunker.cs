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
        // >>> LAB 08.1: parse sections, then split long sections with overlap.
        if (maxChars <= 0 || overlapChars < 0 || overlapChars >= maxChars)
            throw new ArgumentException("Need 0 <= overlapChars < maxChars.");

        var chunks = new List<DocumentChunk>();
        var path = new List<(int Level, string Title)>();
        var current = new List<string>();
        var heading = "";

        void Flush()
        {
            var text = string.Join('\n', current).Trim();
            current.Clear();
            if (text.Length == 0) return;
            foreach (var piece in Split(text, maxChars, overlapChars))
                chunks.Add(new DocumentChunk($"{sourceId}#{chunks.Count}", sourceId, heading, piece));
        }

        foreach (var rawLine in markdown.Replace("\r\n", "\n").Split('\n'))
        {
            var level = HeadingLevel(rawLine);
            if (level > 0)
            {
                Flush();
                path.RemoveAll(h => h.Level >= level);
                path.Add((level, rawLine[(level + 1)..].Trim()));
                heading = string.Join(" > ", path.Select(h => h.Title));
            }
            else
            {
                current.Add(rawLine);
            }
        }
        Flush();
        return chunks;

        static int HeadingLevel(string line)
        {
            var n = 0;
            while (n < line.Length && line[n] == '#') n++;
            return n is >= 1 and <= 6 && line.Length > n && line[n] == ' ' ? n : 0;
        }

        static IEnumerable<string> Split(string text, int max, int overlap)
        {
            var start = 0;
            while (true)
            {
                if (text.Length - start <= max)
                {
                    var last = text[start..].Trim();
                    if (last.Length > 0) yield return last;
                    yield break;
                }
                var end = start + max;
                var cut = text.LastIndexOfAny([' ', '\n', '\t'], end - 1, max / 2);
                if (cut > start) end = cut;
                yield return text[start..end].Trim();
                start = Math.Max(end - overlap, start + 1);
            }
        }
        // <<< LAB 08.1
    }
}
