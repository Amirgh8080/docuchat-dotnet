using DocuChat.Application.Abstractions;
using DocuChat.Application.Chunking;
using DocuChat.Domain;

namespace DocuChat.Application.Services;

public sealed class DocumentIngestionService(
    IEnumerable<IDocumentParser> parsers,
    IEmbeddingService embeddingService,
    IChunkVectorStore vectorStore) : IDocumentIngestionService
{
    public async Task<IngestResult> IngestAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var parser = parsers.FirstOrDefault(p => p.CanParse(fileName))
            ?? throw new NotSupportedException($"No parser registered for '{fileName}'.");

        var pages = await parser.ExtractPagesAsync(content, cancellationToken);
        var documentId = Guid.NewGuid();
        var chunks = new List<Chunk>();

        foreach (var page in pages)
        {
            foreach (var chunkText in TextChunker.Split(page.Text))
            {
                var embedding = await embeddingService.EmbedAsync(chunkText, cancellationToken);
                chunks.Add(new Chunk(Guid.NewGuid(), documentId, page.PageNumber, chunkText, embedding));
            }
        }

        await vectorStore.UpsertAsync(chunks, cancellationToken);

        return new IngestResult(documentId, fileName, chunks.Count);
    }
}
