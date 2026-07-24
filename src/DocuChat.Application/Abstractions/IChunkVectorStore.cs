using DocuChat.Domain;

namespace DocuChat.Application.Abstractions;

public interface IChunkVectorStore
{
    Task UpsertAsync(IEnumerable<Chunk> chunks, CancellationToken cancellationToken = default);
}
