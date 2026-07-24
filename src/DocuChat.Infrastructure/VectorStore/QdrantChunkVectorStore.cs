using CommunityToolkit.VectorData.Qdrant;
using DocuChat.Application.Abstractions;
using DocuChat.Domain;
using Microsoft.Extensions.VectorData;
using Qdrant.Client;

namespace DocuChat.Infrastructure.VectorStore;

/// <summary>
/// <see cref="IChunkVectorStore"/> backed by Qdrant via CommunityToolkit.VectorData.Qdrant.
/// </summary>
/// <remarks>
/// The <see cref="QdrantClient"/> and collection wrapper are created lazily on first
/// <see cref="UpsertAsync"/> call, not in the constructor: building a gRPC channel for a
/// misconfigured/unreachable endpoint must not prevent the DI container itself from being built
/// (e.g. in CI or unit tests that never call ingestion), only actually talking to Qdrant should.
/// </remarks>
public sealed class QdrantChunkVectorStore : IChunkVectorStore
{
    private readonly QdrantOptions _options;
    private readonly Lazy<QdrantCollection<Guid, QdrantChunkRecord>> _collection;

    public QdrantChunkVectorStore(QdrantOptions options)
    {
        _options = options;
        _collection = new Lazy<QdrantCollection<Guid, QdrantChunkRecord>>(CreateCollection);
    }

    public async Task UpsertAsync(IEnumerable<Chunk> chunks, CancellationToken cancellationToken = default)
    {
        var collection = _collection.Value;
        await collection.EnsureCollectionExistsAsync(cancellationToken);

        var records = chunks.Select(ToRecord);
        await collection.UpsertAsync(records, cancellationToken);
    }

    private QdrantCollection<Guid, QdrantChunkRecord> CreateCollection()
    {
        var client = new QdrantClient(new Uri(_options.Endpoint));
        return new QdrantCollection<Guid, QdrantChunkRecord>(
            client,
            _options.CollectionName,
            ownsClient: true,
            options: new QdrantCollectionOptions());
    }

    private static QdrantChunkRecord ToRecord(Chunk chunk) => new()
    {
        Id = chunk.Id,
        DocumentId = chunk.DocumentId.ToString(),
        Page = chunk.Page,
        Text = chunk.Text,
        Embedding = chunk.Embedding,
    };
}
