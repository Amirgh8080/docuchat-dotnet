using DocuChat.Application.Chunking;

namespace DocuChat.Tests.Chunking;

public class TextChunkerTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\t  \n")]
    public void Split_EmptyOrWhitespaceInput_ReturnsNoChunks(string input)
    {
        var chunks = TextChunker.Split(input);

        Assert.Empty(chunks);
    }

    [Fact]
    public void Split_TextShorterThanOneChunk_ReturnsSingleChunkWithWholeText()
    {
        var text = BuildText(100);

        var chunks = TextChunker.Split(text);

        var chunk = Assert.Single(chunks);
        Assert.Equal(text, chunk);
    }

    [Fact]
    public void Split_TextExactlyOneChunkSize_ReturnsSingleChunkWithNoTrailer()
    {
        var text = BuildText(TextChunker.ChunkSize);

        var chunks = TextChunker.Split(text);

        var chunk = Assert.Single(chunks);
        Assert.Equal(text, chunk);
    }

    [Fact]
    public void Split_ProducesChunksOfExpectedSize_WithFiftyCharacterOverlap()
    {
        // 1000 chars => step (500-50=450) yields chunks starting at 0, 450, 900:
        // lengths 500, 500, 100 - the first two are full-size, the last is the remainder.
        var text = BuildText(1000);

        var chunks = TextChunker.Split(text);

        Assert.Equal(3, chunks.Count);
        Assert.Equal(500, chunks[0].Length);
        Assert.Equal(500, chunks[1].Length);
        Assert.Equal(100, chunks[2].Length);

        // Consecutive chunks must overlap by exactly ChunkOverlap (50) characters: the tail of
        // chunk[i] equals the head of chunk[i + 1].
        for (var i = 0; i < chunks.Count - 1; i++)
        {
            var tailOfCurrent = chunks[i][^TextChunker.ChunkOverlap..];
            var headOfNext = chunks[i + 1][..TextChunker.ChunkOverlap];
            Assert.Equal(tailOfCurrent, headOfNext);
        }

        // Every chunk must be a verbatim substring of the source text at its expected offset.
        Assert.Equal(text[..500], chunks[0]);
        Assert.Equal(text.Substring(450, 500), chunks[1]);
        Assert.Equal(text.Substring(900, 100), chunks[2]);
    }

    [Fact]
    public void Split_TextExactMultipleOfStepSize_HasNoTrailingEmptyOrDuplicateChunk()
    {
        // step = ChunkSize - ChunkOverlap = 450, so 900 chars is an exact multiple of the step.
        var step = TextChunker.ChunkSize - TextChunker.ChunkOverlap;
        var text = BuildText(step * 2);

        var chunks = TextChunker.Split(text);

        Assert.Equal(2, chunks.Count);
        Assert.Equal(500, chunks[0].Length);
        Assert.Equal(450, chunks[1].Length);
        Assert.Equal(text.Substring(450, 450), chunks[1]);

        // No trailing empty/duplicate third chunk should be produced.
        Assert.DoesNotContain(chunks, c => c.Length == 0);
    }

    /// <summary>
    /// Builds a deterministic string of the given length using a repeating A-Z cycle, so
    /// substrings at different offsets are distinguishable in assertions/failure messages.
    /// </summary>
    private static string BuildText(int length) =>
        string.Create(length, 0, (span, _) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = (char)('A' + (i % 26));
            }
        });
}
