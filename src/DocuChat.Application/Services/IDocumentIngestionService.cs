namespace DocuChat.Application.Services;

public sealed record IngestResult(Guid DocumentId, string FileName, int ChunkCount);

public interface IDocumentIngestionService
{
    Task<IngestResult> IngestAsync(Stream content, string fileName, CancellationToken cancellationToken = default);
}
