using AiGateway.Rag;

namespace AiGateway.Tests.Lab08;

[Trait("Lab", "08"), Trait("Step", "08.1")]
public class ChunkerTests
{
    private const string Doc = """
        Intro text before any heading.

        # Policy
        Top level text.

        ## Rate limits
        60 requests per minute.

        ### Bursts
        Short bursts are allowed.

        ## Budgets
        10 USD per month.

        ## Empty

        # Other
        Final words.
        """;

    [Fact]
    public void Splits_by_headings_with_heading_paths()
    {
        var chunks = MarkdownChunker.Chunk("policy.md", Doc);
        Assert.Equal(
            ["", "Policy", "Policy > Rate limits", "Policy > Rate limits > Bursts", "Policy > Budgets", "Other"],
            chunks.Select(c => c.Heading));
        Assert.Equal("60 requests per minute.", chunks[2].Text);
    }

    [Fact]
    public void Ids_are_sequential_and_carry_the_source()
    {
        var chunks = MarkdownChunker.Chunk("policy.md", Doc);
        Assert.Equal(Enumerable.Range(0, chunks.Count).Select(i => $"policy.md#{i}"), chunks.Select(c => c.Id));
        Assert.All(chunks, c => Assert.Equal("policy.md", c.SourceId));
    }

    [Fact]
    public void Hash_without_space_is_not_a_heading() =>
        Assert.Single(MarkdownChunker.Chunk("x", "#hashtag is text\nmore text"));

    [Fact]
    public void Long_sections_are_split_into_overlapping_windows()
    {
        var words = string.Join(' ', Enumerable.Range(0, 100).Select(i => $"w{i:D3}")); // 100 × 5 chars - 1 = 499 chars
        var chunks = MarkdownChunker.Chunk("long", "# Long\n" + words, maxChars: 100, overlapChars: 20);

        Assert.True(chunks.Count >= 5);
        Assert.All(chunks, c => Assert.True(c.Text.Length <= 100));
        Assert.All(chunks, c => Assert.Equal("Long", c.Heading));
        // Cuts at whitespace: every chunk starts and ends with a whole word.
        Assert.All(chunks, c => Assert.Matches(@"^w\d{3}( w\d{3})*$", c.Text));
        // Overlap: the last word of each chunk appears again in the next one.
        for (var i = 0; i < chunks.Count - 1; i++)
            Assert.Contains(chunks[i].Text.Split(' ').Last(), chunks[i + 1].Text);
        // Nothing is lost.
        Assert.Equal("w099", chunks[^1].Text.Split(' ').Last());
    }

    [Theory]
    [InlineData(100, 100)]
    [InlineData(100, -1)]
    [InlineData(0, 0)]
    public void Invalid_sizes_are_rejected(int max, int overlap) =>
        Assert.Throws<ArgumentException>(() => MarkdownChunker.Chunk("x", "text", max, overlap));
}
