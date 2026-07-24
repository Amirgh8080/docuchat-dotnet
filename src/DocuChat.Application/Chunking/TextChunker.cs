namespace DocuChat.Application.Chunking;

/// <summary>
/// Character-based sliding-window splitter. Size/overlap match the chunk_size=500,
/// chunk_overlap=50 contract shared with the docuchat-rag (Python) twin.
/// </summary>
public static class TextChunker
{
    public const int ChunkSize = 500;
    public const int ChunkOverlap = 50;

    public static IReadOnlyList<string> Split(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var chunks = new List<string>();
        var step = ChunkSize - ChunkOverlap;

        for (var start = 0; start < text.Length; start += step)
        {
            var length = Math.Min(ChunkSize, text.Length - start);
            chunks.Add(text.Substring(start, length));

            if (start + length >= text.Length)
            {
                break;
            }
        }

        return chunks;
    }
}
